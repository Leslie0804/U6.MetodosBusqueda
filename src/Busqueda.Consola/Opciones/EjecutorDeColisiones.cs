using Busqueda.Consola.Interfaz;
using Busqueda.Core.Experimentos;

namespace Busqueda.Consola.Opciones;

/// <summary>Muestra el experimento de colisiones en forma de tabla; lo usan el menú y los argumentos.</summary>
internal sealed class EjecutorDeColisiones
{
    private const string Formato = "{0,-18} {1,-24} {2,7} {3,-5} {4,10} {5,11} {6,8} {7,12} {8,12}";

    private readonly TextWriter _salida;

    /// <summary>Crea el ejecutor. O(1).</summary>
    public EjecutorDeColisiones(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Ejecuta el experimento y escribe la tabla de resultados. O(n) promedio por combinación, con n = 10 000 claves.</summary>
    public IReadOnlyList<ResultadoDeColisiones> Ejecutar()
    {
        _salida.WriteLine($"Se insertan {ExperimentoDeColisiones.CantidadDeClaves:N0} claves en tablas con encadenamiento.");
        _salida.WriteLine($"Claves con patrón: 0, {ExperimentoDeColisiones.PasoDelPatron}, {2 * ExperimentoDeColisiones.PasoDelPatron}, ... (múltiplos de {ExperimentoDeColisiones.PasoDelPatron}).");
        _salida.WriteLine();
        _salida.WriteLine(string.Format(Formato, "Claves", "Dispersión", "m", "Primo", "Ocupadas", "Colisiones", "Máx.", "Iter. éxito", "Iter. fallo"));
        _salida.WriteLine(new string('-', 118));

        IReadOnlyList<ResultadoDeColisiones> resultados = new ExperimentoDeColisiones().Ejecutar();
        foreach (ResultadoDeColisiones r in resultados)
        {
            _salida.WriteLine(string.Format(
                Formato, r.Claves, r.Dispersion, r.Capacidad.ToString("N0"), r.CapacidadEsPrima ? "sí" : "no",
                r.Estadisticas.CubetasOcupadas.ToString("N0"), r.Estadisticas.Colisiones.ToString("N0"),
                r.Estadisticas.LongitudMaxima, r.IteracionesExitosaPromedio.ToString("N2"), r.IteracionesFallidaPromedio.ToString("N2")));
        }

        _salida.WriteLine();
        Mensajes.Exito(_salida, "Experimento de colisiones terminado. Compara cómo cambian las cubetas ocupadas con claves múltiplos de 100.");
        return resultados;
    }

    /// <summary>Guarda los resultados en CSV. O(r), con r renglones.</summary>
    public void Exportar(IReadOnlyList<ResultadoDeColisiones> resultados, string ruta)
    {
        ExportadorCsv.Guardar(ExportadorCsv.ConvertirColisiones(resultados), ruta);
        Mensajes.Exito(_salida, $"Resultados guardados en: {Path.GetFullPath(ruta)}");
    }
}
