using System.Data.Common;
using CrazyZoo.Core.Persistence;
using CrazyZoo.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrazyZoo.Data;

// Vol.5: sama leping IWorldStorage, teostus EF Core'iga (SqlWorldStorage teeb sama ADO.NET-iga).
// path = maailma nimi andmebaasis (nt "default").
public class EfWorldStorage : IWorldStorage
{
    private readonly IDbContextFactory<ZooDbContext> _factory;

    public EfWorldStorage(IDbContextFactory<ZooDbContext> factory)
    {
        _factory = factory;
    }

    public async Task SaveAsync(WorldDto world, string path, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(world);

        try
        {
            // Üks tööühik = üks uus kontekst
            await using ZooDbContext db = await _factory.CreateDbContextAsync(token);

            // Vanade ridade kustutamine ja uute lisamine peavad õnnestuma koos → üks tehing
            await using var tx = await db.Database.BeginTransactionAsync(token);

            WorldEntity? entity = await db.Worlds.SingleOrDefaultAsync(w => w.Name == path, token);
            if (entity == null)
            {
                entity = new WorldEntity { Name = path };
                db.Worlds.Add(entity);
            }
            else
            {
                // Selle maailma vanad loomad ja rühmad (enne loomad, neil on välisvõti rühmale)
                int worldId = entity.Id;
                await db.Animals.Where(x => x.WorldId == worldId).ExecuteDeleteAsync(token);
                await db.Groups.Where(x => x.WorldId == worldId).ExecuteDeleteAsync(token);
            }

            entity.Version = world.Version;
            entity.SavedAt = DateTime.UtcNow;

            // Rühmad ja loomad lisatakse navigeerimisomaduste kaudu.
            // EF täidab välisvõtmed (WorldId, GroupId) ise.
            var groupsById = new Dictionary<int, GroupEntity>();
            foreach (GroupDto g in world.Groups)
            {
                var group = new GroupEntity { Id = g.Id, Name = g.Name, AnimalType = g.AnimalType };
                entity.Groups.Add(group);
                groupsById[g.Id] = group;
            }

            foreach (AnimalDto a in world.Animals)
            {
                if (!groupsById.TryGetValue(a.GroupId, out GroupEntity? group))
                    throw new WorldStorageException($"Loomal {a.Id} on tundmatu rühm {a.GroupId}.");

                AnimalEntity animal = AnimalEntity.Create(a.Type); // konkreetne tüüp → Type-veerg
                animal.Id = a.Id;
                animal.Name = a.Name;
                animal.Energy = a.Energy;
                animal.Hunger = a.Hunger;
                animal.Mood = a.Mood;
                animal.ReactionCount = a.ReactionCount;
                group.Animals.Add(animal);
            }

            await db.SaveChangesAsync(token); // INSERT/UPDATE käsud
            await tx.CommitAsync(token);      // alles nüüd on kõik kinnitatud
            // Vea korral tehingut ei kinnitata: await using tühistab selle (rollback).
        }
        catch (Exception ex) when (ex is DbException or DbUpdateException
                                      or InvalidOperationException or ArgumentException)
        {
            throw new WorldStorageException("Salvestamine andmebaasi ebaõnnestus (EF Core): " + ex.Message, ex);
        }
    }

    public async Task<WorldDto> LoadAsync(string path, CancellationToken token = default)
    {
        try
        {
            await using ZooDbContext db = await _factory.CreateDbContextAsync(token);

            // Ainult lugemine → AsNoTracking.
            // Include + ThenInclude laeb rühmad ja nende loomad kaasa (eager loading).
            WorldEntity entity = await db.Worlds
                .AsNoTracking()
                .Include(w => w.Groups)
                    .ThenInclude(g => g.Animals)
                .SingleOrDefaultAsync(w => w.Name == path, token)
                ?? throw new WorldStorageException($"Andmebaasis pole maailma nimega '{path}'.");

            var dto = new WorldDto { Version = entity.Version };

            foreach (GroupEntity g in entity.Groups.OrderBy(x => x.Id))
            {
                dto.Groups.Add(new GroupDto { Id = g.Id, Name = g.Name, AnimalType = g.AnimalType });

                foreach (AnimalEntity a in g.Animals.OrderBy(x => x.Id))
                {
                    dto.Animals.Add(new AnimalDto
                    {
                        Id = a.Id,
                        Type = a.TypeKey, // EF lõi Type-veeru järgi õige alamklassi (nt MonkeyEntity)
                        Name = a.Name,
                        Energy = a.Energy,
                        Hunger = a.Hunger,
                        Mood = a.Mood,
                        ReactionCount = a.ReactionCount,
                        GroupId = g.Id
                    });
                }
            }

            // Kontrolli ja maailma (tüübid, hoidlad, reaktsioonid) loob sama WorldMapper.FromDto
            return dto;
        }
        catch (Exception ex) when (ex is DbException or InvalidOperationException)
        {
            throw new WorldStorageException("Laadimine andmebaasist ebaõnnestus (EF Core): " + ex.Message, ex);
        }
    }
}
