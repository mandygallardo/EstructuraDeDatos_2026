using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Crear arreglo de 100 calificaciones
            int[] calificaciones = new int[100];

            // Generador de números aleatorios
            Random rng = new Random();

            // Llenar el arreglo con valores entre 0 y 100
            for (int i = 0; i < calificaciones.Length; i++)
            {
                calificaciones[i] = rng.Next(0, 101);
            }

            Console.WriteLine("========================================");
            Console.WriteLine("ESTADO INICIAL: CALIFICACIONES DESORDENADAS");
            Console.WriteLine("========================================");

            ImprimirArreglo(calificaciones);

            OrdenarPorBurbuja(calificaciones);

            Console.WriteLine("\n========================================");
            Console.WriteLine("ESTADO FINAL: CALIFICACIONES ORDENADAS");
            Console.WriteLine("========================================");

            ImprimirArreglo(calificaciones);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("\n[ERROR] Índice fuera de rango.");
            Console.WriteLine(ex.Message);
            Console.WriteLine("Revisa los límites de los ciclos.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n[ERROR INESPERADO]");
            Console.WriteLine(ex.Message);
        }
    }

    // Método para imprimir el arreglo
    static void ImprimirArreglo(int[] arreglo)
    {
        Console.WriteLine(string.Join(", ", arreglo));
    }

    // Bubble Sort optimizado
    static void OrdenarPorBurbuja(int[] arreglo)
    {
        int n = arreglo.Length;
        int contadorIntercambios = 0;
        bool swapped;

        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                if (arreglo[j] > arreglo[j + 1])
                {
                    // Intercambio usando tuplas
                    (arreglo[j], arreglo[j + 1]) = (arreglo[j + 1], arreglo[j]);

                    contadorIntercambios++;
                    swapped = true;
                }
            }

            // Si no hubo intercambios, ya está ordenado
            if (!swapped)
            {
                break;
            }
        }

        Console.WriteLine($"\nTotal de intercambios realizados: {contadorIntercambios}");
    }
}