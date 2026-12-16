using Busqueda.Core.Comun;

namespace Busqueda.Consola.Interfaz;

/// <summary>Escribe en la consola cada iteración de una búsqueda.</summary>
internal sealed class ObservadorEnConsola : IObservadorDeBusqueda
{
    private readonly TextWriter _salida;

    /// <summary>Crea el observador. O(1).</summary>
    public ObservadorEnConsola(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Escribe "Iteración n: descripción". O(longitud de la descripción).</summary>
    public void AlIterar(int numeroDeIteracion, string descripcion) =>
        _salida.WriteLine($"  Iteración {numeroDeIteracion}: {descripcion}");
}
