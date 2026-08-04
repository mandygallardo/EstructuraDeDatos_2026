using System.Diagnostics;

namespace ProyectoFinal;

/// <summary>
/// Implementa el algoritmo Selection Sort y genera métricas del proceso.
/// </summary>
public static class SelectionSorter
{
    public static MetricasOrdenacion OrdenarPorSeleccion(RegistroDatos[] datos)
    {
        MetricasOrdenacion metricas = new MetricasOrdenacion();

        Stopwatch cronometro = Stopwatch.StartNew();

        int n = datos.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int indiceMinimo = i;

            for (int j = i + 1; j < n; j++)
            {
                metricas.TotalComparaciones++;

                if (datos[j].Valor < datos[indiceMinimo].Valor)
                {
                    indiceMinimo = j;
                }
            }

            if (indiceMinimo != i)
            {
                (datos[i], datos[indiceMinimo]) = (datos[indiceMinimo], datos[i]);

                metricas.TotalIntercambios++;
            }
        }

        cronometro.Stop();

        metricas.TiempoMs = cronometro.Elapsed.TotalMilliseconds;

        return metricas;
    }
}