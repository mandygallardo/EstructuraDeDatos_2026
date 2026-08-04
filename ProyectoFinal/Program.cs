using System;

namespace ProyectoFinal;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Random random = new Random();

            RegistroDatos[] registros = new RegistroDatos[20];

            for (int i = 0; i < registros.Length; i++)
            {
                registros[i] = new RegistroDatos(
                    i + 1,
                    Math.Round(random.NextDouble() * 1000, 2),
                    $"Registro {i + 1}"
                );
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("        DATOS SIN ORDENAR");
            Console.WriteLine("==========================================");

            Mostrar(registros);

            MetricasOrdenacion metricas = SelectionSorter.OrdenarPorSeleccion(registros);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("        DATOS ORDENADOS");
            Console.WriteLine("==========================================");

            Mostrar(registros);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("            MÉTRICAS");
            Console.WriteLine("==========================================");

            Console.WriteLine(metricas);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocurrió un error:");
            Console.WriteLine(ex.Message);
        }
    }

    static void Mostrar(RegistroDatos[] registros)
    {
        foreach (RegistroDatos registro in registros)
        {
            Console.WriteLine(registro);
        }
    }
}