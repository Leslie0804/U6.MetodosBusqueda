using Busqueda.Consola.Interfaz;
using Busqueda.Consola.Opciones;
using Busqueda.Core.Experimentos;

namespace Busqueda.Consola;

/// <summary>
/// Permite correr los experimentos o la demostración sin menú:
/// <code>
/// dotnet run --project src/Busqueda.Consola -- --experimento completo --csv resultados.csv
/// dotnet run --project src/Busqueda.Consola -- --colisiones --csv colisiones.csv
/// dotnet run --project src/Busqueda.Consola -- --demo
/// </code>
/// </summary>
internal sealed class ModoPorArgumentos
{
    private const int CodigoDeExito = 0;
    private const int CodigoDeArgumentosInvalidos = 1;
    private const string ArgumentoExperimento = "--experimento";
    private const string ArgumentoColisiones = "--colisiones";
    private const string ArgumentoCsv = "--csv";
    private const string ArgumentoDemo = "--demo";
    private const string ArgumentoAyuda = "--ayuda";
    private const string ExperimentoCompleto = "completo";
    private const string ExperimentoRapido = "rapido";

    private readonly ContextoDeConsola _contexto;

    /// <summary>Crea el modo por argumentos. O(1).</summary>
    public ModoPorArgumentos(ContextoDeConsola contexto)
    {
        _contexto = contexto;
    }

    /// <summary>Interpreta los argumentos y ejecuta la acción pedida. O(costo del modo elegido).</summary>
    /// <returns>0 si todo salió bien; 1 si los argumentos no son válidos.</returns>
    public int Ejecutar(string[] argumentos) => argumentos[0] switch
    {
        ArgumentoExperimento => EjecutarExperimento(argumentos),
        ArgumentoColisiones => EjecutarColisiones(argumentos),
        ArgumentoDemo => EjecutarDemostracion(),
        ArgumentoAyuda => MostrarAyuda(CodigoDeExito),
        _ => MostrarAyuda(CodigoDeArgumentosInvalidos),
    };

    /// <summary>Corre el experimento completo o el rápido y exporta el CSV. O(costo del experimento).</summary>
    /// <param name="argumentos">Argumentos de la línea de comandos.</param>
    /// <returns>0 si terminó bien; 1 si el tipo de experimento no existe.</returns>
    private int EjecutarExperimento(string[] argumentos)
    {
        string tipo = argumentos.Length > 1 && !argumentos[1].StartsWith("--", StringComparison.Ordinal)
            ? argumentos[1]
            : ExperimentoCompleto;
        ConfiguracionDelExperimento? configuracion = tipo switch
        {
            ExperimentoCompleto => ConfiguracionDelExperimento.Completa,
            ExperimentoRapido => ConfiguracionDelExperimento.Rapida,
            _ => null,
        };

        if (configuracion is null)
        {
            Mensajes.Error(_contexto.Salida, $"Tipo de experimento desconocido: \"{tipo}\". Usa \"{ExperimentoCompleto}\" o \"{ExperimentoRapido}\".");
            return CodigoDeArgumentosInvalidos;
        }

        var ejecutor = new EjecutorDeExperimento(_contexto.Salida);
        ejecutor.Describir(configuracion);
        IReadOnlyList<ResultadoDeExperimento> resultados = ejecutor.Ejecutar(configuracion);
        ejecutor.Exportar(resultados, BuscarRutaCsv(argumentos) ?? $"resultados-busqueda-{tipo}.csv");
        return CodigoDeExito;
    }

    /// <summary>Corre el experimento de colisiones y exporta el CSV. O(n) con n = 10 000 claves por combinación.</summary>
    /// <param name="argumentos">Argumentos de la línea de comandos.</param>
    /// <returns>Siempre 0.</returns>
    private int EjecutarColisiones(string[] argumentos)
    {
        var ejecutor = new EjecutorDeColisiones(_contexto.Salida);
        ejecutor.Exportar(ejecutor.Ejecutar(), BuscarRutaCsv(argumentos) ?? "resultados-colisiones.csv");
        return CodigoDeExito;
    }

    /// <summary>Corre la demostración automática de casos límite. O(1): los datos son fijos y pequeños.</summary>
    /// <returns>Siempre 0.</returns>
    private int EjecutarDemostracion()
    {
        new OpcionDemostracionAutomatica(_contexto).Ejecutar();
        return CodigoDeExito;
    }

    /// <summary>Busca el valor que sigue a <c>--csv</c>. O(a), con a argumentos.</summary>
    /// <param name="argumentos">Argumentos de la línea de comandos.</param>
    /// <returns>La ruta indicada o <c>null</c> si no se indicó.</returns>
    private static string? BuscarRutaCsv(string[] argumentos)
    {
        int posicion = Array.IndexOf(argumentos, ArgumentoCsv);
        bool tieneValor = posicion >= 0 && posicion + 1 < argumentos.Length;
        return tieneValor ? argumentos[posicion + 1] : null;
    }

    /// <summary>Escribe la forma de uso del programa. O(1).</summary>
    /// <param name="codigoDeSalida">Código que se devuelve después de mostrar la ayuda.</param>
    /// <returns>El mismo código recibido.</returns>
    private int MostrarAyuda(int codigoDeSalida)
    {
        TextWriter salida = _contexto.Salida;
        salida.WriteLine("Uso:");
        salida.WriteLine("  Busqueda.Consola                                          Abre el menú interactivo.");
        salida.WriteLine("  Busqueda.Consola --experimento [completo|rapido] [--csv ruta]  Corre el experimento y exporta a CSV.");
        salida.WriteLine("  Busqueda.Consola --colisiones [--csv ruta]                Corre el experimento de colisiones.");
        salida.WriteLine("  Busqueda.Consola --demo                                   Corre la demostración de casos límite.");
        salida.WriteLine("  Busqueda.Consola --ayuda                                  Muestra esta ayuda.");
        return codigoDeSalida;
    }
}
