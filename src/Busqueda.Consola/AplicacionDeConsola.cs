using Busqueda.Consola.Interfaz;
using Busqueda.Consola.Opciones;
using Busqueda.Core.Experimentos;

namespace Busqueda.Consola;

/// <summary>
/// Arma el menú y decide si el programa corre de forma interactiva o con argumentos de línea
/// de comandos. Recibe la entrada y la salida como parámetros para poder probarlo con texto.
/// </summary>
internal sealed class AplicacionDeConsola
{
    private const int CodigoDeExito = 0;

    private readonly ContextoDeConsola _contexto;

    /// <summary>Crea la aplicación. O(1).</summary>
    /// <param name="lector">De dónde se leen los datos.</param>
    /// <param name="salida">Dónde se escribe.</param>
    public AplicacionDeConsola(TextReader lector, TextWriter salida)
    {
        _contexto = new ContextoDeConsola(new EntradaDeUsuario(lector, salida), salida, new VistaDeArreglo(salida));
    }

    /// <summary>Ejecuta el programa. O(costo de la opción o del modo elegido).</summary>
    /// <param name="argumentos">Argumentos de la línea de comandos; vacío para el menú.</param>
    /// <returns>Código de salida del proceso (0 = éxito).</returns>
    public int Ejecutar(string[] argumentos)
    {
        try
        {
            if (argumentos.Length > 0)
            {
                return new ModoPorArgumentos(_contexto).Ejecutar(argumentos);
            }

            CrearMenu().Ejecutar();
            return CodigoDeExito;
        }
        catch (EntradaTerminadaException)
        {
            _contexto.Salida.WriteLine();
            Mensajes.Aviso(_contexto.Salida, "La entrada se cerró; el programa termina.");
            return CodigoDeExito;
        }
    }

    /// <summary>Arma el menú con una opción por funcionalidad, en el orden en que se muestran. O(1).</summary>
    private MenuPrincipal CrearMenu() => new(_contexto,
    [
        new OpcionBuscarEnLista(_contexto),
        new OpcionTablaHashInteractiva(_contexto),
        new OpcionExperimento(_contexto, "Experimento rápido (N = 1 000 y 10 000)", ConfiguracionDelExperimento.Rapida),
        new OpcionExperimento(_contexto, "Experimento completo (N = 1 000 a 1 000 000)", ConfiguracionDelExperimento.Completa),
        new OpcionColisiones(_contexto),
        new OpcionDemostracionAutomatica(_contexto),
    ]);
}
