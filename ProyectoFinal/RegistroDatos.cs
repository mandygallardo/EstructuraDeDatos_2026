namespace ProyectoFinal;

/// <summary>
/// Representa un registro de datos inmutable.
/// </summary>
public readonly struct RegistroDatos
{
    public int Id { get; }

    public double Valor { get; }

    public string Etiqueta { get; }

    public RegistroDatos(int id, double valor, string etiqueta)
    {
        Id = id;
        Valor = valor;
        Etiqueta = etiqueta;
    }

    public override string ToString()
    {
        return $"ID: {Id,-3} | Valor: {Valor,8:F2} | Etiqueta: {Etiqueta}";
    }
}