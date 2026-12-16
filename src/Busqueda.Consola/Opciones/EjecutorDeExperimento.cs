using System.Diagnostics;
using Busqueda.Consola.Interfaz;
using Busqueda.Core.Experimentos;

namespace Busqueda.Consola.Opciones;

/// <summary>Corre el experimento principal y lo exporta; lo usan el menú y el modo por argumentos.</summary>
internal sealed class EjecutorDeExperimento
{
    private readonly TextWriter _salida;

    /// <summary>Crea el ejecutor. O(1).</summary>
    public EjecutorDeExperimento(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Describe la configuración. O(1).</summary>
    public void Describir(ConfiguracionDelExperimento configuracion)
    {
        _salida.WriteLine($"Tamaños N: {string.Join(", ", configuracion.Tamanos.Select(tamano => tamano.ToString("N0")))}");
        _salida.WriteLine($"Búsquedas por tamaño: {configuracion.BusquedasExitosas:N0} exitosas y {configuracion.BusquedasFallidas:N0} fallidas");
        _salida.WriteLine($"Semilla: {configuracion.Semilla}. Datos: enteros distintos en [0, 10·N).");
        _salida.WriteLine("Técnicas: secuencial, secuencial con corte, binaria, hash con encadenamiento (α = 0.5, 1, 2) y con sondeo lineal (α = 0.5, 0.75, 0.9).");
    }

    /// <summary>Ejecuta el experimento mostrando el avance. O(costo del experimento).</summary>
    public IReadOnlyList<ResultadoDeExperimento> Ejecutar(ConfiguracionDelExperimento configuracion)
    {
        var reporte = new ReporteDeExperimento(_salida);
        reporte.EscribirEncabezado();
        long inicio = Stopwatch.GetTimestamp();
        IReadOnlyList<ResultadoDeExperimento> resultados = new Experimento(configuracion, CatalogoDeEstrategias.Crear).Ejecutar(reporte);
        reporte.EscribirResumen(resultados, Stopwatch.GetElapsedTime(inicio));
        return resultados;
    }

    /// <summary>Guarda los resultados en CSV. O(r), con r renglones.</summary>
    public void Exportar(IReadOnlyList<ResultadoDeExperimento> resultados, string ruta)
    {
        ExportadorCsv.Guardar(ExportadorCsv.ConvertirBusquedas(resultados), ruta);
        Mensajes.Exito(_salida, $"Resultados guardados en: {Path.GetFullPath(ruta)}");
    }
}
