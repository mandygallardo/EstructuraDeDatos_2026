namespace ProyectoFinal;

/// <summary>
/// Almacena las métricas obtenidas durante el proceso de ordenamiento.
/// </summary>
public class MetricasOrdenacion
{
    public int Comparaciones { get; set; }

    public int Intercambios { get; set; }

    public double TiempoMs { get; set; }

    public override string ToString()
    {
        return
            $"Comparaciones : {Comparaciones}\n" +
            $"Intercambios  : {Intercambios}\n" +
            $"Tiempo (ms)   : {TiempoMs:F3} ms";
    }
}