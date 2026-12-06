namespace CrazyZoo.Core;

// Vol.5 (DDD): väärtusobjekt (Value Object).
// Nimel pole oma Id-d: kaks nime sama tekstiga on võrdsed (record võrdleb sisu järgi).
// Nime reegel (mitte tühi, max 20 märki, tühikud eemaldatakse) on ainult siin.
public sealed record AnimalName
{
    public const int MaxLength = 20;

    public string Value { get; }

    public AnimalName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Nimi ei tohi olla tühi.");

        string trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
            throw new ArgumentException($"Nimi on liiga pikk (max {MaxLength} märki).");

        Value = trimmed;
    }

    public override string ToString() => Value;
}
