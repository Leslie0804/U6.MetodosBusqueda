using System.Globalization;
using System.Text;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Experimentos;

/// <summary>
/// Exporta los resultados a CSV con punto decimal fijo (cultura invariante), para que el archivo
/// se lea igual en cualquier computadora.
/// </summary>
public static class ExportadorCsv
{
    /// <summary>Encabezado del CSV del experimento principal.</summary>
    public const string EncabezadoDeBusquedas =
        "tecnica,tamano,factor_de_carga,tipo,busquedas,comparaciones_promedio,iteraciones_promedio,iteraciones_maximas,iteraciones_teoricas,tiempo_promedio_ns,preparacion_ms,correcto";

    /// <summary>Encabezado del CSV del experimento de colisiones.</summary>
    public const string EncabezadoDeColisiones =
        "claves,dispersion,capacidad,capacidad_prima,cantidad,cubetas_ocupadas,colisiones,cadena_maxima,iteraciones_exitosa,iteraciones_fallida";

    private static readonly CultureInfo Invariante = CultureInfo.InvariantCulture;

    /// <summary>Genera el CSV del experimento principal. O(r).</summary>
    /// <param name="resultados">Resultados del experimento.</param>
    /// <returns>El texto CSV con encabezado.</returns>
    public static string ConvertirBusquedas(IEnumerable<ResultadoDeExperimento> resultados)
    {
        Validar.NoNulo(resultados);
        var texto = new StringBuilder().AppendLine(EncabezadoDeBusquedas);
        foreach (ResultadoDeExperimento r in resultados)
        {
            string factor = double.IsNaN(r.FactorDeCarga) ? string.Empty : r.FactorDeCarga.ToString("F4", Invariante);
            texto.AppendLine(string.Join(',',
                Escapar(r.Tecnica), r.Tamano.ToString(Invariante), factor, r.Exitosa ? "exitosa" : "fallida",
                r.Busquedas.ToString(Invariante), r.ComparacionesPromedio.ToString("F4", Invariante),
                r.IteracionesPromedio.ToString("F4", Invariante), r.IteracionesMaximas.ToString(Invariante),
                r.IteracionesTeoricas.ToString("F4", Invariante), r.TiempoPromedioNs.ToString("F2", Invariante),
                r.TiempoDePreparacionMs.ToString("F4", Invariante), r.TodasCorrectas ? "si" : "no"));
        }

        return texto.ToString();
    }

    /// <summary>Genera el CSV del experimento de colisiones. O(r).</summary>
    /// <param name="resultados">Resultados del experimento de colisiones.</param>
    /// <returns>El texto CSV con encabezado.</returns>
    public static string ConvertirColisiones(IEnumerable<ResultadoDeColisiones> resultados)
    {
        Validar.NoNulo(resultados);
        var texto = new StringBuilder().AppendLine(EncabezadoDeColisiones);
        foreach (ResultadoDeColisiones r in resultados)
        {
            texto.AppendLine(string.Join(',',
                Escapar(r.Claves), Escapar(r.Dispersion), r.Capacidad.ToString(Invariante), r.CapacidadEsPrima ? "si" : "no",
                r.Estadisticas.Cantidad.ToString(Invariante), r.Estadisticas.CubetasOcupadas.ToString(Invariante),
                r.Estadisticas.Colisiones.ToString(Invariante), r.Estadisticas.LongitudMaxima.ToString(Invariante),
                r.IteracionesExitosaPromedio.ToString("F4", Invariante), r.IteracionesFallidaPromedio.ToString("F4", Invariante)));
        }

        return texto.ToString();
    }

    /// <summary>Escribe un texto CSV en un archivo UTF-8. O(longitud del contenido).</summary>
    /// <param name="contenido">Texto CSV.</param>
    /// <param name="ruta">Archivo de destino; se reemplaza si existe.</param>
    public static void Guardar(string contenido, string ruta)
    {
        Validar.NoNulo(contenido);
        Validar.RutaConTexto(ruta);
        File.WriteAllText(ruta, contenido, Encoding.UTF8);
    }

    /// <summary>Encierra el texto entre comillas si contiene comas o comillas (RFC 4180). O(longitud del texto).</summary>
    private static string Escapar(string texto) =>
        texto.Contains(',') || texto.Contains('"')
            ? $"\"{texto.Replace("\"", "\"\"")}\""
            : texto;
}
