using System;
using System.Diagnostics;

namespace ProyectoFinal;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Proyecto Final - Fase 2";

        EjecutarPrueba(
            "Aleatorio",
            100,
            GenerarRegistros(100));

        Console.WriteLine("\nPresiona una tecla para continuar...");
        Console.ReadKey();

        EjecutarPrueba(
            "Aleatorio",
            1000,
            GenerarRegistros(1000));

        Console.WriteLine("\nPresiona una tecla para continuar...");
        Console.ReadKey();

        EjecutarPrueba(
        "Aleatorio",
        10000,
        GenerarRegistros(10000));

        Console.WriteLine("\nProceso terminado.");
        Console.ReadKey();
    }

    static void EjecutarPrueba(
    string caso,
    int cantidad,
    RegistroDatos[] originales)
    {
        Console.Clear();

        Console.WriteLine("===============================================");
        Console.WriteLine(" PROYECTO FINAL - FASE 2");
        Console.WriteLine(" COMPARACIÓN DE ALGORITMOS");
        Console.WriteLine("===============================================");

        Console.WriteLine($"\nCaso de prueba: {caso}");
        Console.WriteLine($"Cantidad de registros: {cantidad}");

        RegistroDatos[] datosSelection = (RegistroDatos[])originales.Clone();
        RegistroDatos[] datosQuick = (RegistroDatos[])originales.Clone();

        Stopwatch reloj = new Stopwatch();

        reloj.Start();
        MetricasOrdenacion metricasSelection =
            SelectionSorter.Ordenar(datosSelection);
        reloj.Stop();

        metricasSelection.TiempoMs = reloj.Elapsed.TotalMilliseconds;

        reloj.Reset();

        reloj.Start();
        MetricasOrdenacion metricasQuick =
            QuickSorter.Ordenar(datosQuick);
        reloj.Stop();

        metricasQuick.TiempoMs = reloj.Elapsed.TotalMilliseconds;

        MostrarResultados(
            metricasSelection,
            metricasQuick,
            datosSelection,
            datosQuick);
    }
       static RegistroDatos[] GenerarRegistros(int cantidad)
{
    Random random = new Random();

    RegistroDatos[] registros = new RegistroDatos[cantidad];

    for (int i = 0; i < cantidad; i++)
    {
        int id = random.Next(1, cantidad * 10);

        string hash = CrearHash();

        double pesoBytes = Math.Round(
            random.NextDouble() * 5000 + 100,
            2);

        registros[i] = new RegistroDatos(
            id,
            hash,
            pesoBytes);
    }

    return registros;
}

static RegistroDatos[] GenerarRegistrosOrdenados(int cantidad)
{
    RegistroDatos[] registros = new RegistroDatos[cantidad];

    for (int i = 0; i < cantidad; i++)
    {
        registros[i] = new RegistroDatos(
            i + 1,
            CrearHash(),
            Math.Round((i + 1) * 10.5, 2));
    }

    return registros;
}

static RegistroDatos[] GenerarRegistrosInvertidos(int cantidad)
{
    RegistroDatos[] registros = new RegistroDatos[cantidad];

    int id = cantidad;

    for (int i = 0; i < cantidad; i++)
    {
        registros[i] = new RegistroDatos(
            id--,
            CrearHash(),
            Math.Round((i + 1) * 10.5, 2));
    }

    return registros;
}

static RegistroDatos[] GenerarRegistrosRepetidos(int cantidad)
{
    Random random = new Random();

    RegistroDatos[] registros = new RegistroDatos[cantidad];

    for (int i = 0; i < cantidad; i++)
    {
        registros[i] = new RegistroDatos(
            random.Next(1, 11),
            CrearHash(),
            Math.Round(random.NextDouble() * 5000 + 100, 2));
    }

    return registros;
}

static string CrearHash()
{
    return Guid.NewGuid()
        .ToString("N")
        .Substring(0, 12)
        .ToUpper();
}

static void MostrarResultados(
    MetricasOrdenacion selection,
    MetricasOrdenacion quick,
    RegistroDatos[] datosSelection,
    RegistroDatos[] datosQuick)
{
        Console.WriteLine();
        Console.WriteLine("===============================================");
        Console.WriteLine("RESULTADOS DE LA COMPARACIÓN");
        Console.WriteLine("===============================================");

        Console.WriteLine("\nSelection Sort");
        Console.WriteLine(selection);

        Console.WriteLine("\nQuickSort");
        Console.WriteLine(quick);

        Console.WriteLine("\nVerificación");

        Console.WriteLine($"Selection Sort: {(EstaOrdenado(datosSelection) ? "Correcto" : "Incorrecto")}");
        Console.WriteLine($"QuickSort      : {(EstaOrdenado(datosQuick) ? "Correcto" : "Incorrecto")}");

        Console.WriteLine();

        if (selection.TiempoMs < quick.TiempoMs)
        {
            Console.WriteLine("Selection Sort fue más rápido.");
        }
        else if (quick.TiempoMs < selection.TiempoMs)
        {
            Console.WriteLine("QuickSort fue más rápido.");
        }
        else
        {
            Console.WriteLine("Ambos algoritmos tardaron lo mismo.");
        }
    }

    static bool EstaOrdenado(RegistroDatos[] datos)
    {
        for (int i = 0; i < datos.Length - 1; i++)
        {
            if (datos[i].Id > datos[i + 1].Id)
            {
                return false;
            }
        }

        return true;
    }
}