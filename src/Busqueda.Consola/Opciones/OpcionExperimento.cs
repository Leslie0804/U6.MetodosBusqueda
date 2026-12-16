using Busqueda.Core.Experimentos;

namespace Busqueda.Consola.Opciones;

/// <summary>Opción del menú que corre el experimento con una configuración fija.</summary>
internal sealed class OpcionExperimento : IOpcionDeMenu
{
    private readonly ContextoDeConsola _contexto;
    private readonly ConfiguracionDelExperimento _configuracion;
    private readonly EjecutorDeExperimento _ejecutor;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionExperimento(ContextoDeConsola contexto, string titulo, ConfiguracionDelExperimento configuracion)
    {
        _contexto = contexto;
        Titulo = titulo;
        _configuracion = configuracion;
        _ejecutor = new EjecutorDeExperimento(contexto.Salida);
    }

    /// <inheritdoc />
    public string Titulo { get; }

    /// <inheritdoc />
    public void Ejecutar()
    {
        _ejecutor.Describir(_configuracion);
        if (!_contexto.Entrada.Confirmar("¿Iniciar el experimento?"))
        {
            return;
        }

        IReadOnlyList<ResultadoDeExperimento> resultados = _ejecutor.Ejecutar(_configuracion);
        if (_contexto.Entrada.Confirmar("¿Exportar los resultados a un archivo CSV?"))
        {
            _ejecutor.Exportar(resultados, _contexto.Entrada.LeerTextoOPredeterminado("Nombre del archivo", "resultados-busqueda.csv"));
        }
    }
}
