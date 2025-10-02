namespace Domain.ValueObjects;

public record class Sku
{
    public string Value { get; }

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("SKU required.", nameof(value));
        Value = value.ToUpperInvariant();
    }

    public override string ToString() => Value;

}
