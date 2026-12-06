namespace CrazyZoo.Data.Entities;

// Rühm (hoidla). Võti on (WorldId, Id): rühma Id on unikaalne maailma sees.
public class GroupEntity
{
    public int WorldId { get; set; }
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // Millist tüüpi loomad selles rühmas elavad, nt "Monkey"
    public string AnimalType { get; set; } = "";

    public WorldEntity? World { get; set; }

    // Üks-paljudele: rühmas on mitu looma (rühmakuuluvus)
    public List<AnimalEntity> Animals { get; set; } = [];
}
