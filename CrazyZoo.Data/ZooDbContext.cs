using CrazyZoo.Core;
using CrazyZoo.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrazyZoo.Data;

// EF Core kontekst. Kaardistus on Fluent API-ga, et domeeniklassid (CrazyZoo.Core) ei sõltuks EF-ist.
public class ZooDbContext : DbContext
{
    public ZooDbContext(DbContextOptions<ZooDbContext> options)
        : base(options)
    {
    }

    public DbSet<WorldEntity> Worlds => Set<WorldEntity>();
    public DbSet<GroupEntity> Groups => Set<GroupEntity>();
    public DbSet<AnimalEntity> Animals => Set<AnimalEntity>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Maailm
        var world = model.Entity<WorldEntity>();
        world.ToTable("Worlds");
        world.HasKey(w => w.Id);
        world.Property(w => w.Name).HasMaxLength(100).IsRequired();
        world.HasIndex(w => w.Name).IsUnique();

        // Rühm
        var group = model.Entity<GroupEntity>();
        group.ToTable("AnimalGroups");
        group.HasKey(g => new { g.WorldId, g.Id });
        group.Property(g => g.Name).HasMaxLength(50).IsRequired();
        group.Property(g => g.AnimalType).HasMaxLength(20).IsRequired();
        group.HasOne(g => g.World)
            .WithMany(w => w.Groups)
            .HasForeignKey(g => g.WorldId)
            .OnDelete(DeleteBehavior.Cascade);

        // Loom
        var animal = model.Entity<AnimalEntity>();
        animal.ToTable("Animals", t =>
        {
            t.HasCheckConstraint("CK_Animals_Energy", "[Energy] BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_Animals_Hunger", "[Hunger] BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_Animals_Mood", "[Mood] BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_Animals_ReactionCount", "[ReactionCount] >= 0");
        });
        animal.HasKey(a => new { a.WorldId, a.Id });
        animal.Property(a => a.Name).HasMaxLength(20).IsRequired();
        animal.HasOne(a => a.Group)
            .WithMany(g => g.Animals)
            .HasForeignKey(a => new { a.WorldId, a.GroupId })
            .OnDelete(DeleteBehavior.Cascade);

        // Pärilus: TPH. Type-veeru väärtus = domeeniklassi nimi, nt "Monkey".
        animal.UseTphMappingStrategy();
        animal.HasDiscriminator<string>("Type")
            .HasValue<MonkeyEntity>(nameof(Monkey))
            .HasValue<PenguinEntity>(nameof(Penguin))
            .HasValue<LionEntity>(nameof(Lion))
            .HasValue<ParrotEntity>(nameof(Parrot))
            .HasValue<DolphinEntity>(nameof(Dolphin))
            .HasValue<ElephantEntity>(nameof(Elephant))
            .HasValue<SquirrelEntity>(nameof(Squirrel));
        animal.Property<string>("Type").HasMaxLength(20).IsRequired();
    }
}
