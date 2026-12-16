using System.Diagnostics;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Experimentos;

/// <summary>
/// Experimento principal: para cada N genera datos distintos y busca las mismas claves
/// existentes e inexistentes con cada técnica, acumulando comparaciones, iteraciones y tiempo.
/// </summary>
public sealed class Experimento
{
    private static readonly TimeSpan TiempoMinimoPorLote = TimeSpan.FromMilliseconds(100);
    private const int RepeticionesMaximasDeLote = 1_000;
    private const int TamanoDeCalentamiento = 2_000;
    private const int BusquedasDeCalentamiento = 50;

    private readonly ConfiguracionDelExperimento _configuracion;
    private readonly Func<IReadOnlyList<IEstrategiaDeBusqueda>> _crearEstrategias;

    /// <summary>Crea el experimento. O(1).</summary>
    /// <param name="configuracion">Tamaños y número de búsquedas.</param>
    /// <param name="crearEstrategias">Fábrica de las técnicas que se comparan.</param>
    public Experimento(ConfiguracionDelExperimento configuracion, Func<IReadOnlyList<IEstrategiaDeBusqueda>> crearEstrategias)
    {
        Validar.NoNulo(configuracion);
        Validar.NoNulo(crearEstrategias);
        _configuracion = configuracion;
        _crearEstrategias = crearEstrategias;
    }

    /// <summary>Ejecuta todas las combinaciones. O(Σ (preparación + b · costo de una búsqueda)) sobre todos los tamaños y técnicas, con b búsquedas.</summary>
    /// <param name="avance">Recibe cada resultado en cuanto está listo; puede ser nulo.</param>
    /// <returns>Dos resultados (exitosa y fallida) por técnica y tamaño.</returns>
    public IReadOnlyList<ResultadoDeExperimento> Ejecutar(IProgress<ResultadoDeExperimento>? avance = null)
    {
        var generador = new GeneradorDeClaves(_configuracion.Semilla);
        Calentar(generador);
        var resultados = new List<ResultadoDeExperimento>();
        foreach (int tamano in _configuracion.Tamanos)
        {
            ConjuntoDePrueba conjunto = generador.Generar(tamano, _configuracion.BusquedasExitosas, _configuracion.BusquedasFallidas);
            foreach (IEstrategiaDeBusqueda estrategia in _crearEstrategias())
            {
                double preparacionMs = MedirPreparacion(estrategia, conjunto.Datos);
                AgregarResultado(resultados, avance, MedirLote(estrategia, conjunto.ClavesExistentes, tamano, exitosa: true, preparacionMs));
                AgregarResultado(resultados, avance, MedirLote(estrategia, conjunto.ClavesInexistentes, tamano, exitosa: false, preparacionMs));
            }
        }

        return resultados;
    }

    /// <summary>
    /// Ejecuta cada técnica una vez con pocos datos antes de medir, para que la primera
    /// medición no incluya la compilación del código en su primera llamada. O(costo de preparar 2 000 datos con cada técnica).
    /// </summary>
    private void Calentar(GeneradorDeClaves generador)
    {
        ConjuntoDePrueba conjunto = generador.Generar(TamanoDeCalentamiento, BusquedasDeCalentamiento, BusquedasDeCalentamiento);
        foreach (IEstrategiaDeBusqueda estrategia in _crearEstrategias())
        {
            estrategia.Preparar(conjunto.Datos);
            foreach (int clave in conjunto.ClavesExistentes.Concat(conjunto.ClavesInexistentes))
            {
                estrategia.Buscar(clave);
            }
        }
    }

    /// <summary>Guarda un resultado y lo informa al avance, si alguien lo escucha. O(1) amortizado.</summary>
    /// <param name="resultados">Lista de resultados.</param>
    /// <param name="avance">Receptor del avance, o <c>null</c>.</param>
    /// <param name="resultado">Resultado nuevo.</param>
    private static void AgregarResultado(List<ResultadoDeExperimento> resultados, IProgress<ResultadoDeExperimento>? avance, ResultadoDeExperimento resultado)
    {
        resultados.Add(resultado);
        avance?.Report(resultado);
    }

    /// <summary>Mide el tiempo real de la preparación (copiar, ordenar o construir la tabla). O(costo de la preparación).</summary>
    /// <param name="estrategia">Técnica que se prepara.</param>
    /// <param name="datos">N datos del experimento.</param>
    /// <returns>Milisegundos de la preparación.</returns>
    private static double MedirPreparacion(IEstrategiaDeBusqueda estrategia, int[] datos)
    {
        long inicio = Stopwatch.GetTimestamp();
        estrategia.Preparar(datos);
        return Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
    }

    /// <summary>
    /// Busca todas las claves una vez para contar operaciones y verificar resultados; después
    /// repite el lote completo hasta acumular 100 ms para medir el tiempo con precisión. O(b · costo de una búsqueda) más la medición del tiempo.
    /// </summary>
    private static ResultadoDeExperimento MedirLote(IEstrategiaDeBusqueda estrategia, int[] claves, int tamano, bool exitosa, double preparacionMs)
    {
        long comparaciones = 0;
        long iteraciones = 0;
        long iteracionesMaximas = 0;
        bool todasCorrectas = true;

        foreach (int clave in claves)
        {
            ResultadoDeBusqueda resultado = estrategia.Buscar(clave);
            comparaciones += resultado.Comparaciones;
            iteraciones += resultado.Iteraciones;
            iteracionesMaximas = Math.Max(iteracionesMaximas, resultado.Iteraciones);
            todasCorrectas &= EsCorrecto(estrategia, resultado, clave, exitosa);
        }

        int busquedas = Math.Max(claves.Length, 1);
        return new ResultadoDeExperimento(
            estrategia.Nombre,
            tamano,
            estrategia.FactorDeCarga,
            exitosa,
            claves.Length,
            (double)comparaciones / busquedas,
            (double)iteraciones / busquedas,
            iteracionesMaximas,
            estrategia.IteracionesTeoricas(tamano, exitosa),
            MedirTiempoPorBusqueda(estrategia, claves),
            preparacionMs,
            todasCorrectas);
    }

    /// <summary>Comprueba que la búsqueda haya respondido lo esperado y, si encontró, que la posición contenga la clave. O(1).</summary>
    /// <param name="estrategia">Técnica que hizo la búsqueda.</param>
    /// <param name="resultado">Resultado obtenido.</param>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="debeExistir">Si la clave está en los datos.</param>
    /// <returns><c>true</c> si el resultado es correcto.</returns>
    private static bool EsCorrecto(IEstrategiaDeBusqueda estrategia, ResultadoDeBusqueda resultado, int clave, bool debeExistir) =>
        resultado.Encontrado == debeExistir
        && (!resultado.Encontrado || estrategia.ConfirmarHallazgo(resultado, clave));

    /// <summary>Repite el lote completo hasta acumular al menos 100 ms y divide entre las búsquedas hechas, porque una sola búsqueda dura menos que la resolución del reloj. O(r · b · costo de una búsqueda), con r repeticiones y b claves.</summary>
    /// <param name="estrategia">Técnica medida.</param>
    /// <param name="claves">Lote de claves.</param>
    /// <returns>Nanosegundos promedio por búsqueda.</returns>
    private static double MedirTiempoPorBusqueda(IEstrategiaDeBusqueda estrategia, int[] claves)
    {
        if (claves.Length == 0)
        {
            return 0;
        }

        long busquedasHechas = 0;
        TimeSpan acumulado = TimeSpan.Zero;
        for (int repeticion = 0; repeticion < RepeticionesMaximasDeLote && acumulado < TiempoMinimoPorLote; repeticion++)
        {
            long inicio = Stopwatch.GetTimestamp();
            foreach (int clave in claves)
            {
                estrategia.Buscar(clave);
            }

            acumulado += Stopwatch.GetElapsedTime(inicio);
            busquedasHechas += claves.Length;
        }

        return acumulado.TotalNanoseconds / busquedasHechas;
    }
}
