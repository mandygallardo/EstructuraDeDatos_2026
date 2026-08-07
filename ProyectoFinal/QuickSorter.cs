namespace ProyectoFinal;

public static class QuickSorter
{
    public static MetricasOrdenacion Ordenar(RegistroDatos[] datos)
    {
        MetricasOrdenacion metricas = new MetricasOrdenacion();

        QuickSort(datos, 0, datos.Length - 1, metricas);

        return metricas;
    }

    private static void QuickSort(
        RegistroDatos[] datos,
        int izquierda,
        int derecha,
        MetricasOrdenacion metricas)
    {
        if (izquierda >= derecha)
            return;

        int indice = Particionar(datos, izquierda, derecha, metricas);

        QuickSort(datos, izquierda, indice, metricas);
        QuickSort(datos, indice + 1, derecha, metricas);
    }

    private static int Particionar(
        RegistroDatos[] datos,
        int izquierda,
        int derecha,
        MetricasOrdenacion metricas)
    {
        RegistroDatos pivote = datos[(izquierda + derecha) / 2];

        int i = izquierda - 1;
        int j = derecha + 1;

        while (true)
        {
            do
            {
                i++;
                metricas.TotalComparaciones++;
            }
            while (datos[i].Id < pivote.Id);

            do
            {
                j--;
                metricas.TotalComparaciones++;
            }
            while (datos[j].Id > pivote.Id);

            if (i >= j)
                return j;

            (datos[i], datos[j]) = (datos[j], datos[i]);
            metricas.TotalIntercambios++;
        }
    }
}