namespace Busqueda.Core.Dispersion;

/// <summary>
/// Función de dispersión (hash): convierte una clave en un índice de cubeta entre 0 y
/// capacidad - 1. Una buena función reparte las claves de forma uniforme y se calcula en O(1).
/// </summary>
/// <typeparam name="TClave">Tipo de las claves.</typeparam>
public interface IFuncionDeDispersion<in TClave>
{
    /// <summary>Nombre para menús y reportes.</summary>
    string Nombre { get; }

    /// <summary>Calcula la cubeta de una clave. O(1).</summary>
    /// <param name="clave">Clave que se dispersa.</param>
    /// <param name="capacidad">Número de cubetas de la tabla (al menos 1).</param>
    /// <returns>Un índice entre 0 y capacidad - 1.</returns>
    int Calcular(TClave clave, int capacidad);
}
