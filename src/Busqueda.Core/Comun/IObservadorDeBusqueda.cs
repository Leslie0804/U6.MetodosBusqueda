namespace Busqueda.Core.Comun;

/// <summary>
/// Recibe una descripción de cada vuelta del ciclo de búsqueda. Permite mostrar la traza paso
/// a paso sin que los algoritmos dependan de la consola.
/// </summary>
public interface IObservadorDeBusqueda
{
    /// <summary>Se llama al terminar cada iteración.</summary>
    /// <param name="numeroDeIteracion">Número de la iteración, empezando en 1.</param>
    /// <param name="descripcion">Qué se revisó y qué se decidió.</param>
    void AlIterar(int numeroDeIteracion, string descripcion);
}
