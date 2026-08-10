namespace ProyectoFinal;

/// <summary>
/// Implementa una tabla dinámica utilizando
/// una lista simplemente enlazada.
/// </summary>
public class TablaDinamica
{
    private NodoRegistro? cabeza;
    private int contadorRegistros;

    public TablaDinamica()
    {
        cabeza = null;
        contadorRegistros = 0;
    }

    public int CantidadRegistros
    {
        get { return contadorRegistros; }
    }

    public void InsertarInicio(RegistroDatos dato)
    {
        NodoRegistro nuevo = new NodoRegistro(dato);

        nuevo.Siguiente = cabeza;
        cabeza = nuevo;

        contadorRegistros++;
    }

    public void InsertarFinal(RegistroDatos dato)
    {
        NodoRegistro nuevo = new NodoRegistro(dato);

        if (cabeza == null)
        {
            cabeza = nuevo;
        }
        else
        {
            NodoRegistro actual = cabeza;

            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            actual.Siguiente = nuevo;
        }

        contadorRegistros++;
    }

    public bool EliminarPorId(int id)
    {
        if (cabeza == null)
        {
            return false;
        }

        if (cabeza.Dato.Id == id)
        {
            cabeza = cabeza.Siguiente;
            contadorRegistros--;
            return true;
        }

        NodoRegistro actual = cabeza;

        while (actual.Siguiente != null)
        {
            if (actual.Siguiente.Dato.Id == id)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                contadorRegistros--;
                return true;
            }

            actual = actual.Siguiente;
        }

        return false;
    }
        public RegistroDatos[] ObtenerComoArreglo()
    {
        RegistroDatos[] registros = new RegistroDatos[contadorRegistros];

        NodoRegistro? actual = cabeza;
        int indice = 0;

        while (actual != null)
        {
            registros[indice] = actual.Dato;
            indice++;
            actual = actual.Siguiente;
        }

        return registros;
    }
    public RegistroDatos? BuscarRegistroIndexado(int id)
    {
        RegistroDatos[] registros = ObtenerComoArreglo();

        if (registros.Length == 0)
        {
            return null;
        }

        QuickSorter.Ordenar(registros);

        int izquierda = 0;
        int derecha = registros.Length - 1;
        int comparaciones = 0;

        while (izquierda <= derecha)
        {
            comparaciones++;

            int medio = (izquierda + derecha) / 2;

            if (registros[medio].Id == id)
            {
                Console.WriteLine($"Registro encontrado en {comparaciones} comparaciones.");
                return registros[medio];
            }

            if (registros[medio].Id < id)
            {
                izquierda = medio + 1;
            }
            else
            {
                derecha = medio - 1;
            }
        }

        Console.WriteLine($"Registro no encontrado. Comparaciones realizadas: {comparaciones}");

        return null;
    }
}