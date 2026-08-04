namespace ProyectoFinal;

/// <summary>
/// Almacena las métricas obtenidas durante el proceso de ordenamiento.
/// </summary>
public class MetricasOrdenacion
{
    public int TotalComparaciones { get; set; }

    public int TotalIntercambios { get; set; }

    public double TiempoMs { get; set; }

    public override string ToString()
    {
        return
            $"Comparaciones : {TotalComparaciones}\n" +
            $"Intercambios  : {TotalIntercambios}\n" +
            $"Tiempo (ms)   : {TiempoMs:F3}";
    }
}