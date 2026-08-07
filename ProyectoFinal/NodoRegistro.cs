namespace ProyectoFinal;

/// <summary>
/// Representa un nodo de una lista simplemente enlazada.
/// </summary>
public class NodoRegistro
{
    /// <summary>
    /// Registro almacenado en el nodo.
    /// </summary>
    public RegistroDatos Dato { get; set; }

    /// <summary>
    /// Referencia al siguiente nodo.
    /// </summary>
    public NodoRegistro? Siguiente { get; set; }

    public NodoRegistro(RegistroDatos dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}