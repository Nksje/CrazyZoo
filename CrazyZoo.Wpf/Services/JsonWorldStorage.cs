using System.IO;
using System.Text.Json;
using CrazyZoo.Core.Persistence;

namespace CrazyZoo.Wpf.Services;

// Maailma salvestamine JSON-faili (System.Text.Json)
public class JsonWorldStorage : IWorldStorage
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public async Task SaveAsync(WorldDto world, string path, CancellationToken token = default)
    {
        try
        {
            string json = JsonSerializer.Serialize(world, Options);
            await File.WriteAllTextAsync(path, json, token);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new WorldStorageException("Faili ei saanud kirjutada: " + ex.Message, ex);
        }
    }

    public async Task<WorldDto> LoadAsync(string path, CancellationToken token = default)
    {
        string text;
        try
        {
            text = await File.ReadAllTextAsync(path, token);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new WorldStorageException("Faili ei saanud lugeda: " + ex.Message, ex);
        }

        try
        {
            WorldDto? world = JsonSerializer.Deserialize<WorldDto>(text, Options);
            return world ?? throw new WorldStorageException("JSON-fail on tühi.");
        }
        catch (JsonException ex)
        {
            // Katkine süntaks või vale väärtuse tüüp
            throw new WorldStorageException("Fail ei ole korrektne JSON: " + ex.Message, ex);
        }
    }
}
