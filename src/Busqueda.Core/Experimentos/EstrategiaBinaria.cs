using Busqueda.Core.Arreglos;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Experimentos;

/// <summary>Búsqueda binaria sobre los datos ordenados.</summary>
public sealed class EstrategiaBinaria : IEstrategiaDeBusqueda
{
    private readonly BusquedaBinaria<int> _busqueda = new();
    private ArregloOrdenado<int> _datos = ArregloOrdenado<int>.OrdenarCopia([]);

    /// <inheritdoc />
    public string Nombre => "Binaria";

    /// <inheritdoc />
    public double FactorDeCarga => double.NaN;

    /// <summary>Ordena una copia. O(n log n).</summary>
    public void Preparar(int[] datos) => _datos = ArregloOrdenado<int>.OrdenarCopia(datos);

    /// <inheritdoc />
    public ResultadoDeBusqueda Buscar(int clave) => _busqueda.Buscar(_datos, clave);

    /// <inheritdoc />
    public bool ConfirmarHallazgo(ResultadoDeBusqueda resultado, int clave) => _datos[resultado.Posicion] == clave;

    /// <summary>Exitosa: ≈ log2(n + 1) - 1. Fallida: ≈ log2(n + 1). O(1).</summary>
    public double IteracionesTeoricas(int cantidad, bool exitosa)
    {
        double niveles = Math.Log2(cantidad + 1);
        return exitosa ? niveles - 1 : niveles;
    }
}
