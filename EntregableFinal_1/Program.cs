using System;

class Program
{
    static void Main(string[] args)
    {
        // Generar arreglo de 10,000 matrículas
        int[] matriculas = new int[10000];

        for (int i = 0; i < matriculas.Length; i++)
        {
            matriculas[i] = i + 1;
        }

        // Solicitar matrícula al usuario
        Console.Write("Ingresa la matrícula que deseas buscar: ");

        int objetivo;

        while (!int.TryParse(Console.ReadLine(), out objetivo))
        {
            Console.Write("Entrada inválida. Ingresa únicamente números: ");
        }

        // Variables para contar iteraciones
        int iteracionesLineal;
        int iteracionesBinaria;

        // Ejecutar ambos algoritmos
        int indiceLineal = BusquedaLineal(matriculas, objetivo, out iteracionesLineal);
        int indiceBinaria = BusquedaBinaria(matriculas, objetivo, out iteracionesBinaria);

        // Reporte
        Console.WriteLine("\n=================================");
        Console.WriteLine("      REPORTE DE BÚSQUEDA");
        Console.WriteLine("=================================");
        Console.WriteLine($"Tamaño del arreglo: {matriculas.Length}");
        Console.WriteLine($"Matrícula buscada: {objetivo}");
        Console.WriteLine();

        if (indiceLineal != -1)
            Console.WriteLine($"[Búsqueda Lineal] Matrícula encontrada en el índice {indiceLineal}");
        else
            Console.WriteLine("[Búsqueda Lineal] Matrícula no encontrada");

        Console.WriteLine($"Iteraciones realizadas: {iteracionesLineal}");
        Console.WriteLine();

        if (indiceBinaria != -1)
            Console.WriteLine($"[Búsqueda Binaria] Matrícula encontrada en el índice {indiceBinaria}");
        else
            Console.WriteLine("[Búsqueda Binaria] Matrícula no encontrada");

        Console.WriteLine($"Iteraciones realizadas: {iteracionesBinaria}");

        Console.WriteLine("\n=================================");
        Console.WriteLine("Conclusión");
        Console.WriteLine("La búsqueda lineal revisa los elementos uno por uno.");
        Console.WriteLine("La búsqueda binaria divide el arreglo en mitades,");
        Console.WriteLine("por lo que necesita muchas menos iteraciones.");
        Console.WriteLine("=================================");
    }

    // ----------------------------
    // BÚSQUEDA LINEAL
    // ----------------------------
    static int BusquedaLineal(int[] arreglo, int objetivo, out int iteraciones)
    {
        iteraciones = 0;

        for (int i = 0; i < arreglo.Length; i++)
        {
            iteraciones++;

            if (arreglo[i] == objetivo)
            {
                return i;
            }
        }

        return -1;
    }

    // ----------------------------
    // BÚSQUEDA BINARIA
    // ----------------------------
    static int BusquedaBinaria(int[] arreglo, int objetivo, out int iteraciones)
    {
        iteraciones = 0;

        int izquierda = 0;
        int derecha = arreglo.Length - 1;

        while (izquierda <= derecha)
        {
            iteraciones++;

            int centro = izquierda + (derecha - izquierda) / 2;

            if (arreglo[centro] == objetivo)
            {
                return centro;
            }

            if (arreglo[centro] < objetivo)
            {
                izquierda = centro + 1;
            }
            else
            {
                derecha = centro - 1;
            }
        }

        return -1;
    }
}