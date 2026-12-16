using Busqueda.Core.Arreglos;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Experimentos;

/// <summary>Búsqueda secuencial sobre los datos tal como llegan (sin ordenar).</summary>
public sealed class EstrategiaSecuencial : IEstrategiaDeBusqueda
{
    private readonly BusquedaSecuencial<int> _busqueda = new();
    private int[] _datos = [];

    /// <inheritdoc />
    public string Nombre => "Secuencial";

    /// <inheritdoc />
    public double FactorDeCarga => double.NaN;

    /// <summary>Solo copia los datos: la búsqueda secuencial no necesita preparación. O(n).</summary>
    public void Preparar(int[] datos) => _datos = (int[])datos.Clone();

    /// <inheritdoc />
    public ResultadoDeBusqueda Buscar(int clave) => _busqueda.Buscar(_datos, clave);

    /// <inheritdoc />
    public bool ConfirmarHallazgo(ResultadoDeBusqueda resultado, int clave) => _datos[resultado.Posicion] == clave;

    /// <summary>Exitosa: (n + 1) / 2. Fallida: n. O(1).</summary>
    public double IteracionesTeoricas(int cantidad, bool exitosa) => exitosa ? (cantidad + 1) / 2.0 : cantidad;
}
