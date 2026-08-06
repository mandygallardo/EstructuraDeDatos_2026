namespace ProyectoFinal;

/// <summary>
/// Representa un registro de datos.
/// </summary>
public readonly struct RegistroDatos
{
    public int Id { get; }

    public string HashValidacion { get; }

    public double PesoBytes { get; }

    public RegistroDatos(int id, string hashValidacion, double pesoBytes)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor que cero.", nameof(id));

        if (string.IsNullOrWhiteSpace(hashValidacion))
            throw new ArgumentNullException(nameof(hashValidacion), "El HashValidacion no puede estar vacío.");

        if (pesoBytes <= 0)
            throw new ArgumentOutOfRangeException(nameof(pesoBytes), "El PesoBytes debe ser mayor que cero.");

        Id = id;
        HashValidacion = hashValidacion;
        PesoBytes = pesoBytes;
    }

    public override string ToString()
    {
        return $"ID: {Id,-5} | Hash: {HashValidacion,-15} | Peso: {PesoBytes:F2} bytes";
    }
}