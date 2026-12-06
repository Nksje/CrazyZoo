namespace CrazyZoo.Data.Entities;

// Üks rida = üks salvestatud maailm (nimi, nt "default")
public class WorldEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Version { get; set; }
    public DateTime SavedAt { get; set; }

    // Üks-paljudele: maailmal on mitu rühma
    public List<GroupEntity> Groups { get; set; } = [];
}
