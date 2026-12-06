using System.IO;
using System.Xml.Serialization;
using CrazyZoo.Core.Persistence;

namespace CrazyZoo.Wpf.Services;

// Maailma salvestamine XML-faili (XmlSerializer)
public class XmlWorldStorage : IWorldStorage
{
    private readonly XmlSerializer _serializer = new(typeof(WorldDto));

    public async Task SaveAsync(WorldDto world, string path, CancellationToken token = default)
    {
        try
        {
            await using FileStream stream = File.Create(path);
            _serializer.Serialize(stream, world);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            throw new WorldStorageException("Faili ei saanud kirjutada: " + ex.Message, ex);
        }
    }

    public async Task<WorldDto> LoadAsync(string path, CancellationToken token = default)
    {
        try
        {
            await using FileStream stream = File.OpenRead(path);
            WorldDto? world = _serializer.Deserialize(stream) as WorldDto;
            return world ?? throw new WorldStorageException("XML-fail on tühi.");
        }
        catch (InvalidOperationException ex)
        {
            // "Root element is missing", vale juurelement, vale väärtuse tüüp jne
            string reason = ex.InnerException?.Message ?? ex.Message;
            throw new WorldStorageException("Fail ei ole korrektne XML: " + reason, ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new WorldStorageException("Faili ei saanud lugeda: " + ex.Message, ex);
        }
    }
}
