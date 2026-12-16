namespace Busqueda.Core.Experimentos;

/// <summary>Las nueve variantes que compara el experimento, siempre en el mismo orden.</summary>
public static class CatalogoDeEstrategias
{
    /// <summary>Crea instancias nuevas de todas las estrategias. O(1).</summary>
    /// <returns>Tres búsquedas en arreglos y seis configuraciones de tabla hash.</returns>
    public static IReadOnlyList<IEstrategiaDeBusqueda> Crear() =>
    [
        new EstrategiaSecuencial(),
        new EstrategiaSecuencialOrdenada(),
        new EstrategiaBinaria(),
        new EstrategiaHash(usaEncadenamiento: true, 0.5),
        new EstrategiaHash(usaEncadenamiento: true, 1.0),
        new EstrategiaHash(usaEncadenamiento: true, 2.0),
        new EstrategiaHash(usaEncadenamiento: false, 0.5),
        new EstrategiaHash(usaEncadenamiento: false, 0.75),
        new EstrategiaHash(usaEncadenamiento: false, 0.9),
    ];
}
