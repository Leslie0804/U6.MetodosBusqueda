using Busqueda.Core.Arreglos;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Experimentos;

/// <summary>Búsqueda secuencial con corte sobre los datos ordenados.</summary>
public sealed class EstrategiaSecuencialOrdenada : IEstrategiaDeBusqueda
{
    private readonly BusquedaSecuencialOrdenada<int> _busqueda = new();
    private ArregloOrdenado<int> _datos = ArregloOrdenado<int>.OrdenarCopia([]);

    /// <inheritdoc />
    public string Nombre => "Secuencial con corte";

    /// <inheritdoc />
    public double FactorDeCarga => double.NaN;

    /// <summary>Ordena una copia. O(n log n).</summary>
    public void Preparar(int[] datos) => _datos = ArregloOrdenado<int>.OrdenarCopia(datos);

    /// <inheritdoc />
    public ResultadoDeBusqueda Buscar(int clave) => _busqueda.Buscar(_datos, clave);

    /// <inheritdoc />
    public bool ConfirmarHallazgo(ResultadoDeBusqueda resultado, int clave) => _datos[resultado.Posicion] == clave;

    /// <summary>
    /// Exitosa: (n + 1) / 2. Fallida: n/2 + 1, porque una clave inexistente distribuida
    /// uniformemente tiene en promedio n/2 datos menores, y además se revisa el primer mayor. O(1).
    /// </summary>
    public double IteracionesTeoricas(int cantidad, bool exitosa) => exitosa ? (cantidad + 1) / 2.0 : (cantidad / 2.0) + 1;
}
