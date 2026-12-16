using Busqueda.Core.Dispersion;

namespace Busqueda.Consola.Interfaz;

/// <summary>
/// Dibuja una tabla hash con el índice de cada cubeta y su contenido:
/// <code>
///   Cubeta |  Contenido
///   [   0] |  22 -> 11 -> null
///   [   1] |  (vacía)
/// </code>
/// </summary>
internal sealed class VistaDeTablaHash
{
    private const int AnchoDelIndice = 4;

    private readonly TextWriter _salida;

    /// <summary>Crea la vista. O(1).</summary>
    public VistaDeTablaHash(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Dibuja todas las cubetas y el factor de carga. O(m + n).</summary>
    /// <param name="tabla">Tabla que se dibuja.</param>
    public void Mostrar<TClave, TValor>(ITablaHash<TClave, TValor> tabla) where TClave : notnull
    {
        _salida.WriteLine($"  {tabla.Nombre} | {tabla.Dispersion.Nombre} | m = {tabla.Capacidad} | n = {tabla.Cantidad} | α = {tabla.FactorDeCarga:0.00}");
        _salida.WriteLine("  Cubeta | Contenido");
        foreach (DescripcionDeCubeta cubeta in tabla.DescribirCubetas())
        {
            _salida.WriteLine($"  [{cubeta.Indice.ToString().PadLeft(AnchoDelIndice)}] | {cubeta.Contenido}");
        }
    }

    /// <summary>Escribe las estadísticas de colisiones. O(m + n).</summary>
    /// <param name="estadisticas">Estadísticas calculadas por la tabla.</param>
    public void MostrarEstadisticas(EstadisticasDeTabla estadisticas)
    {
        _salida.WriteLine($"  Claves (n): {estadisticas.Cantidad}");
        _salida.WriteLine($"  Cubetas (m): {estadisticas.Capacidad}");
        _salida.WriteLine($"  Factor de carga α = n/m: {estadisticas.FactorDeCarga:0.000}");
        _salida.WriteLine($"  Cubetas o casillas ocupadas: {estadisticas.CubetasOcupadas}");
        _salida.WriteLine($"  Colisiones (claves fuera de una cubeta propia): {estadisticas.Colisiones}");
        _salida.WriteLine($"  Cadena o sondeo más largo: {estadisticas.LongitudMaxima}");
    }
}
