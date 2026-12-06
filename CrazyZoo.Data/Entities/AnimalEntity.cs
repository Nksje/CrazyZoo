using CrazyZoo.Core;

namespace CrazyZoo.Data.Entities;

// Looma salvestusmudel. Pärilus kaardistatakse TPH-ga (Table Per Hierarchy):
// kõik loomad on ühes tabelis Animals ja veerg Type (discriminator) ütleb konkreetse tüübi.
public abstract class AnimalEntity
{
    public int WorldId { get; set; }
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Energy { get; set; }
    public int Hunger { get; set; }
    public int Mood { get; set; }
    public int ReactionCount { get; set; }

    // Välisvõti rühmale: (WorldId, GroupId) → AnimalGroups (WorldId, Id)
    public int GroupId { get; set; }
    public GroupEntity? Group { get; set; }

    // Tüübi võti, nt "Monkey". Setterit pole, seega EF seda veergu ei loo:
    // tüüp tuleb EF-i taastatud klassist (Type-veeru järgi).
    public abstract string TypeKey { get; }

    // Salvestamine: tüübi võtmest õige alamklass (EF kirjutab selle järgi Type-veeru)
    public static AnimalEntity Create(string typeKey) => typeKey switch
    {
        nameof(Monkey) => new MonkeyEntity(),
        nameof(Penguin) => new PenguinEntity(),
        nameof(Lion) => new LionEntity(),
        nameof(Parrot) => new ParrotEntity(),
        nameof(Dolphin) => new DolphinEntity(),
        nameof(Elephant) => new ElephantEntity(),
        nameof(Squirrel) => new SquirrelEntity(),
        _ => throw new ArgumentException($"Tundmatu loomatüüp: '{typeKey}'.")
    };
}

public class MonkeyEntity : AnimalEntity { public override string TypeKey => nameof(Monkey); }
public class PenguinEntity : AnimalEntity { public override string TypeKey => nameof(Penguin); }
public class LionEntity : AnimalEntity { public override string TypeKey => nameof(Lion); }
public class ParrotEntity : AnimalEntity { public override string TypeKey => nameof(Parrot); }
public class DolphinEntity : AnimalEntity { public override string TypeKey => nameof(Dolphin); }
public class ElephantEntity : AnimalEntity { public override string TypeKey => nameof(Elephant); }
public class SquirrelEntity : AnimalEntity { public override string TypeKey => nameof(Squirrel); }
