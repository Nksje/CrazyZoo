using CrazyZoo.Core.Persistence;

namespace CrazyZoo.Core.Services;

// Vol.5: rakendusteenus (Application Service).
// Korraldab salvestamise ja laadimise sammud. Sõltub ainult lepingust IWorldStorage (DIP),
// seega ei tea ta, kas all on fail, ADO.NET või EF Core.
public class WorldPersistenceService
{
    private readonly IWorldStorage _storage;

    public WorldPersistenceService(IWorldStorage storage)
    {
        _storage = storage;
    }

    // Millise teostuse DI valis (UI näitab seda)
    public string StorageName => _storage.GetType().Name;

    public async Task SaveAsync(ZooWorld world, string location, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(world);

        WorldDto dto = WorldMapper.ToDto(world);        // 1. maailm → andmete koopia
        await _storage.SaveAsync(dto, location, token); // 2. teostus salvestab tervikuna
    }

    // Tagastab UUE maailma. Vea korral WorldStorageException ja senine maailm jääb puutumata.
    public async Task<ZooWorld> LoadAsync(string location, CancellationToken token = default)
    {
        WorldDto dto = await _storage.LoadAsync(location, token); // 1. andmete lugemine

        try
        {
            return WorldMapper.FromDto(dto);                       // 2. kontroll ja uus maailm
        }
        catch (InvalidDataException ex)
        {
            throw new WorldStorageException(ex.Message, ex);
        }
    }
}
