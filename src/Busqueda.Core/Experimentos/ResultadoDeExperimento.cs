namespace Busqueda.Core.Experimentos;

/// <summary>Un renglón de resultados: una técnica, un tamaño y un tipo de búsqueda.</summary>
/// <param name="Tecnica">Nombre de la técnica.</param>
/// <param name="Tamano">N.</param>
/// <param name="FactorDeCarga">α real de la tabla; NaN para los arreglos.</param>
/// <param name="Exitosa">Si se buscaron claves existentes.</param>
/// <param name="Busquedas">Cuántas búsquedas se promediaron.</param>
/// <param name="ComparacionesPromedio">Comparaciones de claves por búsqueda.</param>
/// <param name="IteracionesPromedio">Iteraciones por búsqueda.</param>
/// <param name="IteracionesMaximas">La búsqueda más larga.</param>
/// <param name="IteracionesTeoricas">Promedio que predice la teoría.</param>
/// <param name="TiempoPromedioNs">Tiempo real por búsqueda, en nanosegundos.</param>
/// <param name="TiempoDePreparacionMs">Tiempo para ordenar o construir la tabla, en milisegundos.</param>
/// <param name="TodasCorrectas">Si cada búsqueda dio el resultado esperado.</param>
public sealed record ResultadoDeExperimento(
    string Tecnica,
    int Tamano,
    double FactorDeCarga,
    bool Exitosa,
    int Busquedas,
    double ComparacionesPromedio,
    double IteracionesPromedio,
    long IteracionesMaximas,
    double IteracionesTeoricas,
    double TiempoPromedioNs,
    double TiempoDePreparacionMs,
    bool TodasCorrectas);
