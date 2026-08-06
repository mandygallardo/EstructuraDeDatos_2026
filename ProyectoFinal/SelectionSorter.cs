namespace ProyectoFinal;

public static class SelectionSorter
{
    public static MetricasOrdenacion Ordenar(RegistroDatos[] datos)
    {
        var metricas = new MetricasOrdenacion();

        int n = datos.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int indiceMinimo = i;

            for (int j = i + 1; j < n; j++)
            {
                metricas.Comparaciones++;

                if (datos[j].Id < datos[indiceMinimo].Id)
                {
                    indiceMinimo = j;
                }
            }

            if (indiceMinimo != i)
            {
                (datos[i], datos[indiceMinimo]) = (datos[indiceMinimo], datos[i]);
                metricas.Intercambios++;
            }
        }

        return metricas;
    }
}