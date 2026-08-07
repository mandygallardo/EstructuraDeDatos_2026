using System;

namespace ProyectoFinal;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            TablaDinamica tabla = new TablaDinamica();

            Random random = new Random();

            Console.WriteLine("==========================================");
            Console.WriteLine("        PROYECTO FINAL - FASE 3");
            Console.WriteLine("==========================================");

            for (int i = 1; i <= 15; i++)
            {
                RegistroDatos registro = new RegistroDatos(
                    i,
                    Math.Round(random.NextDouble() * 1000, 2),
                    $"Registro {i}"
                );

                tabla.InsertarFinal(registro);
            }

            Console.WriteLine("\nSe insertaron 15 registros.");

            Console.WriteLine("\nEliminando registro con ID 5...");
            tabla.EliminarPorId(5);

            Console.WriteLine("Eliminando registro con ID 11...");
            tabla.EliminarPorId(11);

            RegistroDatos[] registros = tabla.ObtenerComoArreglo();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("DATOS ANTES DE ORDENAR");
            Console.WriteLine("==========================================");

            Mostrar(registros);

            MetricasOrdenacion metricas =
                QuickSorter.Ordenar(registros);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("DATOS ORDENADOS");
            Console.WriteLine("==========================================");

            Mostrar(registros);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("MÉTRICAS");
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