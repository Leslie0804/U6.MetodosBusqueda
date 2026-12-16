using Busqueda.Core.Experimentos;

namespace Busqueda.Consola.Opciones;

/// <summary>Opción del menú del experimento de colisiones.</summary>
internal sealed class OpcionColisiones : IOpcionDeMenu
{
    private readonly ContextoDeConsola _contexto;
    private readonly EjecutorDeColisiones _ejecutor;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionColisiones(ContextoDeConsola contexto)
    {
        _contexto = contexto;
        _ejecutor = new EjecutorDeColisiones(contexto.Salida);
    }

    /// <inheritdoc />
    public string Titulo => "Experimento de colisiones (función de dispersión y tamaño de tabla)";

    /// <inheritdoc />
    public void Ejecutar()
    {
        IReadOnlyList<ResultadoDeColisiones> resultados = _ejecutor.Ejecutar();
        if (_contexto.Entrada.Confirmar("¿Exportar los resultados a un archivo CSV?"))
        {
            _ejecutor.Exportar(resultados, _contexto.Entrada.LeerTextoOPredeterminado("Nombre del archivo", "resultados-colisiones.csv"));
        }
    }
}
