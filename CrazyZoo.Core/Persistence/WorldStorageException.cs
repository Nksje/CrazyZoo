namespace CrazyZoo.Core.Persistence;

// Vol.5: iga salvestusteostus (JSON, XML, ADO.NET, EF Core) teisendab oma tehnilised vead
// (IOException, JsonException, SqlException, DbUpdateException ...) selleks erindiks.
// Nii ei pea ViewModel teadma, milline salvestusviis all töötab.
public class WorldStorageException : Exception
{
    public WorldStorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
