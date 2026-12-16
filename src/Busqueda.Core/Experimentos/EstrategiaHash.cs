using Busqueda.Core.Comun;
using Busqueda.Core.Dispersion;

namespace Busqueda.Core.Experimentos;

/// <summary>
/// Tabla hash con un factor de carga fijo: la capacidad se elige como el primer primo mayor o
/// igual a n/α, y el máximo permitido se pone por encima de α para que no crezca durante el
/// experimento.
/// </summary>
public sealed class EstrategiaHash : IEstrategiaDeBusqueda
{
    private const double MargenSobreAlfa = 1.05;
    private const double MaximoParaSondeo = 0.95;

    private readonly bool _usaEncadenamiento;
    private readonly double _factorDeCargaObjetivo;
    private ITablaHash<int, int>? _tabla;

    /// <summary>Crea la estrategia. O(1).</summary>
    /// <param name="usaEncadenamiento"><c>true</c> para encadenamiento; <c>false</c> para sondeo lineal.</param>
    /// <param name="factorDeCarga">α objetivo; en sondeo lineal debe ser menor que 0.95.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si α no es válido para el método.</exception>
    public EstrategiaHash(bool usaEncadenamiento, double factorDeCarga)
    {
        double maximo = usaEncadenamiento ? double.MaxValue : MaximoParaSondeo;
        if (!(factorDeCarga > 0 && factorDeCarga < maximo))
        {
            throw new ArgumentOutOfRangeException(nameof(factorDeCarga), factorDeCarga, "El factor de carga no es válido para este método.");
        }

        _usaEncadenamiento = usaEncadenamiento;
        _factorDeCargaObjetivo = factorDeCarga;
    }

    /// <inheritdoc />
    public string Nombre => string.Create(
        System.Globalization.CultureInfo.InvariantCulture,
        $"Hash {(_usaEncadenamiento ? "encadenamiento" : "sondeo lineal")} (α = {_factorDeCargaObjetivo:0.00})");

    /// <summary>Factor de carga real de la tabla construida (puede ser un poco menor que el objetivo).</summary>
    public double FactorDeCarga => _tabla?.FactorDeCarga ?? _factorDeCargaObjetivo;

    /// <summary>Construye la tabla e inserta cada dato con su posición original como valor. O(n) promedio.</summary>
    public void Preparar(int[] datos)
    {
        Validar.NoNulo(datos);
        int capacidad = NumerosPrimos.SiguientePrimo((int)Math.Ceiling(datos.Length / _factorDeCargaObjetivo));
        _tabla = _usaEncadenamiento
            ? new TablaHashEncadenada<int, int>(capacidad, factorDeCargaMaximo: _factorDeCargaObjetivo * MargenSobreAlfa)
            : new TablaHashSondeoLineal<int, int>(capacidad, factorDeCargaMaximo: MaximoParaSondeo);

        for (int posicion = 0; posicion < datos.Length; posicion++)
        {
            _tabla.Insertar(datos[posicion], posicion);
        }
    }

    /// <inheritdoc />
    public ResultadoDeBusqueda Buscar(int clave) => ObtenerTabla().Buscar(clave);

    /// <summary>Confirma con <see cref="ITablaHash{TClave, TValor}.IntentarObtener"/> que la clave está en la tabla. O(1) promedio.</summary>
    public bool ConfirmarHallazgo(ResultadoDeBusqueda resultado, int clave) => ObtenerTabla().IntentarObtener(clave, out _);

    /// <summary>
    /// Encadenamiento: exitosa 1 + α/2, fallida α (nodos revisados). Sondeo lineal (Knuth):
    /// exitosa ½(1 + 1/(1−α)), fallida ½(1 + 1/(1−α)²) (casillas sondeadas). O(1).
    /// </summary>
    public double IteracionesTeoricas(int cantidad, bool exitosa)
    {
        double alfa = FactorDeCarga;
        if (_usaEncadenamiento)
        {
            return exitosa ? 1 + (alfa / 2) : alfa;
        }

        double libre = 1 - alfa;
        return exitosa ? 0.5 * (1 + (1 / libre)) : 0.5 * (1 + (1 / (libre * libre)));
    }

    /// <summary>Devuelve la tabla preparada o informa que falta llamar a Preparar. O(1).</summary>
    /// <returns>La tabla construida.</returns>
    /// <exception cref="InvalidOperationException">Si todavía no se preparó.</exception>
    private ITablaHash<int, int> ObtenerTabla() =>
        _tabla ?? throw new InvalidOperationException("Primero se debe preparar la tabla con Preparar().");
}
