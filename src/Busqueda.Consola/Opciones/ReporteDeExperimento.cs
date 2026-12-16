using Busqueda.Consola.Interfaz;
using Busqueda.Core.Experimentos;

namespace Busqueda.Consola.Opciones;

/// <summary>Escribe cada resultado del experimento como un renglón de tabla.</summary>
internal sealed class ReporteDeExperimento : IProgress<ResultadoDeExperimento>
{
    private const string Formato = "{0,-35} {1,10} {2,-8} {3,12} {4,12} {5,12} {6,10} {7,11} {8,-3}";

    private readonly TextWriter _salida;

    /// <summary>Crea el reporte. O(1).</summary>
    public ReporteDeExperimento(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Escribe los nombres de las columnas. O(1).</summary>
    public void EscribirEncabezado()
    {
        _salida.WriteLine(string.Format(Formato, "Técnica", "N", "Búsqueda", "Comp. prom.", "Iter. prom.", "Iter. teór.", "Iter. máx.", "ns/búsqueda", "OK"));
        _salida.WriteLine(new string('-', 125));
    }

    /// <summary>Escribe un renglón por resultado. O(1).</summary>
    public void Report(ResultadoDeExperimento value)
    {
        _salida.WriteLine(string.Format(
            Formato,
            value.Tecnica,
            value.Tamano.ToString("N0"),
            value.Exitosa ? "exitosa" : "fallida",
            value.ComparacionesPromedio.ToString("N2"),
            value.IteracionesPromedio.ToString("N2"),
            value.IteracionesTeoricas.ToString("N2"),
            value.IteracionesMaximas.ToString("N0"),
            value.TiempoPromedioNs.ToString("N1"),
            value.TodasCorrectas ? "sí" : "NO"));
    }

    /// <summary>Indica si todas las búsquedas dieron el resultado esperado. O(r), con r resultados.</summary>
    public void EscribirResumen(IReadOnlyList<ResultadoDeExperimento> resultados, TimeSpan duracion)
    {
        int correctos = resultados.Count(resultado => resultado.TodasCorrectas);
        string texto = $"{correctos} de {resultados.Count} lotes de búsqueda dieron el resultado esperado. Duración total: {duracion:hh\\:mm\\:ss}.";
        _salida.WriteLine();
        if (correctos == resultados.Count)
        {
            Mensajes.Exito(_salida, texto);
        }
        else
        {
            Mensajes.Error(_salida, texto);
        }
    }
}
