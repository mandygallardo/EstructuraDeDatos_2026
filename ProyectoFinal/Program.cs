using System;

namespace ProyectoFinal;

class Program
{
    static void Main(string[] args)
    {
        TablaDinamica tabla = new TablaDinamica();

        InicializarDatos(tabla);

        bool salir = false;

        do
        {
            Console.Clear();

            Console.WriteLine("==========================================");
            Console.WriteLine("        DATACORE v4.0");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Registros en memoria: {tabla.CantidadRegistros}");
            Console.WriteLine();
            Console.WriteLine("1. Mostrar registros");
            Console.WriteLine("2. Buscar registro por ID");
            Console.WriteLine("3. Eliminar registro");
            Console.WriteLine("0. Salir");
            Console.WriteLine();

            Console.Write("Seleccione una opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":

                    Mostrar(tabla.ObtenerComoArreglo());

                    break;

                case "2":

                    Console.Write("\nIngrese el ID a buscar: ");

                    int idBuscar = int.Parse(Console.ReadLine()!);

                    RegistroDatos? encontrado =
                        tabla.BuscarRegistroIndexado(idBuscar);

                    if (encontrado != null)
                    {
                        Console.WriteLine("\nRegistro encontrado:");
                        Console.WriteLine(encontrado);
                    }

                    break;

                case "3":

                    Console.Write("\nIngrese el ID a eliminar: ");

                    int idEliminar = int.Parse(Console.ReadLine()!);

                    if (tabla.EliminarPorId(idEliminar))
                    {
                        Console.WriteLine("Registro eliminado.");
                    }
                    else
                    {
                        Console.WriteLine("No se encontró el registro.");
                    }

                    break;

                case "0":

                    salir = true;

                    break;

                default:

                    Console.WriteLine("Opción inválida.");

                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (!salir);
    }
        static void InicializarDatos(TablaDinamica tabla)
    {
        Random random = new Random();

        for (int i = 1; i <= 15; i++)
        {
            tabla.InsertarFinal(
                new RegistroDatos(
                    random.Next(1, 100),
                    Math.Round(random.NextDouble() * 1000, 2),
                    $"Registro {i}"
                )
            );
        }
    }

    static void Mostrar(RegistroDatos[] registros)
    {
        Console.WriteLine();

        if (registros.Length == 0)
        {
            Console.WriteLine("No hay registros.");
            return;
        }

        foreach (RegistroDatos registro in registros)
        {
            Console.WriteLine(registro);
        }
    }
}