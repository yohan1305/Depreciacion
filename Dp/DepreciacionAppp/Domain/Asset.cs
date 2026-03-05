namespace DepreciacionAppp.Domain;

public sealed class Asset
{
    public string Name { get; }
    public decimal InitialValue { get; }

    public Asset(string name, decimal initialValue)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del activo no puede estar vacío.", nameof(name));

        if (initialValue < 0m)
            throw new ArgumentOutOfRangeException(nameof(initialValue), "El valor inicial no puede ser negativo.");

        Name = name.Trim();
        InitialValue = initialValue;
    }
}