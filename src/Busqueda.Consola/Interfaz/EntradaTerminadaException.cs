namespace Busqueda.Consola.Interfaz;

/// <summary>
/// Se lanza cuando la entrada estándar se cierra (fin de archivo o Ctrl+Z / Ctrl+D) mientras
/// el programa espera un dato. Permite terminar ordenadamente en lugar de fallar.
/// </summary>
internal sealed class EntradaTerminadaException : Exception
{
    /// <summary>Crea la excepción con un mensaje en español. O(1).</summary>
    public EntradaTerminadaException()
        : base("La entrada estándar se cerró.")
    {
    }
}
