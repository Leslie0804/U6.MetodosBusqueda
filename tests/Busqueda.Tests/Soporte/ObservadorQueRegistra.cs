using Busqueda.Core.Comun;

namespace Busqueda.Tests.Soporte;

/// <summary>Guarda los números de iteración que recibe.</summary>
internal sealed class ObservadorQueRegistra : IObservadorDeBusqueda
{
    /// <summary>Números de iteración recibidos, en orden.</summary>
    public List<int> Iteraciones { get; } = [];

    /// <summary>Registra el número de iteración. O(1) amortizado.</summary>
    /// <param name="numeroDeIteracion">Número de la iteración.</param>
    /// <param name="descripcion">Descripción (no se usa).</param>
    public void AlIterar(int numeroDeIteracion, string descripcion) => Iteraciones.Add(numeroDeIteracion);
}
