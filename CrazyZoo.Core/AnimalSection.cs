namespace CrazyZoo.Core;

// Mittegeneeriline vaade rühmale (hoidlale), et UI saaks kõiki rühmi ühtemoodi kasutada
public interface IAnimalSection
{
    int Id { get; }
    string Name { get; }        // rühma nimi, nt "Ahvid A"
    string TypeName { get; }    // loomatüüp UI jaoks, nt "Ahv"
    string TypeKey { get; }     // loomatüüp faili ja andmebaasi jaoks, nt "Monkey"
    string Title { get; }       // "Ahvid A (Ahv)"
    IReadOnlyList<Animal> Items { get; }

    // Vol.5: domeenireegel (invariant) Items.Count <= Capacity
    int Capacity { get; }
    bool IsFull { get; }

    Animal Create(string name);
    bool Remove(Animal animal);
    string CrazyAction(Animal animal);

    bool Accepts(Animal animal);                // kas loom sobib sellesse rühma
    void AddExisting(Animal animal);            // rühma vahetus: uued naabrid tervitavad
    Animal RestoreAnimal(int id, string name);  // laadimine: keegi ei tervita
}

// Üks rühm = üks tüübipõhine hoidla Repository<T>
public class AnimalSection<T> : IAnimalSection where T : Animal
{
    // Ühes rühmas (aedikus) on 3 kohta
    public const int DefaultCapacity = 3;

    private readonly Repository<T> _repository = new();
    private readonly Func<int, string, T> _creator;
    private readonly Func<int> _nextId;

    public int Id { get; }
    public string Name { get; }
    public string TypeName { get; }
    public string TypeKey => typeof(T).Name;
    public string Title => $"{Name} ({TypeName})";
    public int Capacity { get; }
    public bool IsFull => _repository.Count >= Capacity;

    public AnimalSection(int id, string name, string typeName,
        Func<int, string, T> creator, Func<int> nextId, Action<string> log,
        int capacity = DefaultCapacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        Id = id;
        Name = name;
        TypeName = typeName;
        Capacity = capacity;
        _creator = creator;
        _nextId = nextId;
        _repository.Logged += log;
    }

    public IReadOnlyList<Animal> Items => _repository.GetAll().Cast<Animal>().ToList();

    // Uus loom: ID annab maailm. Kõigepealt kontrollid, alles siis ID ja lisamine.
    public Animal Create(string name)
    {
        var animalName = new AnimalName(name); // vigane nimi → ArgumentException
        EnsureRoom();                          // täis rühm → InvalidOperationException

        T animal = _creator(_nextId(), animalName.Value);
        _repository.Add(animal);
        return animal;
    }

    public bool Remove(Animal animal) => animal is T typed && _repository.Remove(typed);

    public string CrazyAction(Animal animal)
    {
        if (animal is not T typed)
            throw new ArgumentException("Loom ei kuulu sellesse hoidlasse.");
        return _repository.PerformCrazyAction(typed);
    }

    public bool Accepts(Animal animal) => animal is T;

    // Rühma vahetus: tavaline Add, seega uue rühma loomad tervitavad
    public void AddExisting(Animal animal)
    {
        if (animal is not T typed)
            throw new ArgumentException("Vale loomatüüp selle rühma jaoks.");
        EnsureRoom();
        _repository.Add(typed);
    }

    // Laadimine: loom saab salvestatud ID ja lisatakse ilma sündmusteta
    public Animal RestoreAnimal(int id, string name)
    {
        EnsureRoom();
        T animal = _creator(id, name);
        _repository.Restore(animal);
        return animal;
    }

    // Vol.5: invariant Items.Count <= Capacity.
    // Kontroll on ainult siin, seega kehtib see nupu, laadimise ja rühma vahetuse korral.
    private void EnsureRoom()
    {
        if (IsFull)
            throw new InvalidOperationException($"Rühm {Name} on täis ({Capacity} kohta).");
    }
}
