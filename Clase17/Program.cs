using System;

struct Transaccion
{
    public int Id;
    public double Monto;
    public long Timestamp;

    public Transaccion(int id, double monto, long timestamp)
    {
        Id = id;
        Monto = monto;
        Timestamp = timestamp;
    }

    public override string ToString()
    {
        return $"ID: {Id,4} | Monto: ${Monto,10:F2} | Timestamp: {Timestamp}";
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Random random = new Random();

            Transaccion[] transacciones = new Transaccion[10];

            for (int i = 0; i < transacciones.Length; i++)
            {
                transacciones[i] = new Transaccion(
                    random.Next(1000, 9999),
                    Math.Round(random.NextDouble() * 10000, 2),
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + i
                );
            }

            Console.WriteLine("==============================================");
            Console.WriteLine("      BITÁCORA ORIGINAL");
            Console.WriteLine("==============================================");

            MostrarTransacciones(transacciones);

            int desplazamientos = OrdenarPorInsercion(transacciones);

            Console.WriteLine("\n==============================================");
            Console.WriteLine("      BITÁCORA ORDENADA POR ID");
            Console.WriteLine("==============================================");

            MostrarTransacciones(transacciones);

            Console.WriteLine($"\nTotal de desplazamientos: {desplazamientos}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocurrió un error:");
            Console.WriteLine(ex.Message);
        }
    }

    static int OrdenarPorInsercion(Transaccion[] arr)
    {
        int contadorDesplazamientos = 0;
        int n = arr.Length;

        for (int i = 1; i < n; i++)
        {
            Transaccion clave = arr[i];

            int j = i - 1;

            while (j >= 0 && arr[j].Id > clave.Id)
            {
                arr[j + 1] = arr[j];
                contadorDesplazamientos++;
                j--;
            }

            arr[j + 1] = clave;
        }

        return contadorDesplazamientos;
    }

    static void MostrarTransacciones(Transaccion[] arr)
    {
        Console.WriteLine();

        foreach (Transaccion t in arr)
        {
            Console.WriteLine(t);
        }
    }
}