using Busqueda.Consola.Interfaz;

namespace Busqueda.Consola.Opciones;

/// <summary>
/// Muestra el menú, valida la elección y ejecuta la opción. Cualquier error inesperado dentro
/// de una opción se informa y el menú sigue funcionando: el programa no se cierra por un fallo.
/// </summary>
internal sealed class MenuPrincipal
{
    private const int OpcionSalir = 0;
    private const string Separador = "==============================================================";

    private readonly ContextoDeConsola _contexto;
    private readonly IReadOnlyList<IOpcionDeMenu> _opciones;

    /// <summary>Crea el menú con sus opciones, numeradas desde 1. O(1).</summary>
    public MenuPrincipal(ContextoDeConsola contexto, IReadOnlyList<IOpcionDeMenu> opciones)
    {
        _contexto = contexto;
        _opciones = opciones;
    }

    /// <summary>Repite el ciclo mostrar, elegir y ejecutar hasta que el usuario elige salir. O(costo de las opciones elegidas).</summary>
    public void Ejecutar()
    {
        while (true)
        {
            MostrarMenu();
            int eleccion = _contexto.Entrada.LeerEnteroEnRango("Elige una opción: ", OpcionSalir, _opciones.Count);
            if (eleccion == OpcionSalir)
            {
                _contexto.Salida.WriteLine("Programa terminado. Hasta luego.");
                return;
            }

            EjecutarSinDetenerElMenu(_opciones[eleccion - 1]);
            _contexto.Entrada.EsperarEnter();
        }
    }

    /// <summary>Escribe el encabezado con los datos de la alumna y la lista numerada de opciones. O(p), con p opciones.</summary>
    private void MostrarMenu()
    {
        TextWriter salida = _contexto.Salida;
        salida.WriteLine();
        salida.WriteLine(Separador);
        salida.WriteLine(" Unidad 6. Métodos de búsqueda (Estructura de Datos)");
        salida.WriteLine(" Leslie Sofia Perez Romo  |  I25050555  |  III Informática");
        salida.WriteLine(Separador);
        for (int indice = 0; indice < _opciones.Count; indice++)
        {
            salida.WriteLine($" {indice + 1}. {_opciones[indice].Titulo}");
        }

        salida.WriteLine($" {OpcionSalir}. Salir");
        salida.WriteLine(Separador);
    }

    /// <summary>Ejecuta una opción y, si falla, informa el error y regresa al menú en lugar de cerrar el programa. O(costo de la opción).</summary>
    /// <param name="opcion">Opción elegida.</param>
    private void EjecutarSinDetenerElMenu(IOpcionDeMenu opcion)
    {
        try
        {
            Mensajes.Titulo(_contexto.Salida, opcion.Titulo);
            opcion.Ejecutar();
        }
        catch (Exception error) when (error is not EntradaTerminadaException)
        {
            // Límite de la interfaz: aquí se atrapa cualquier falla para informar y seguir,
            // en lugar de que el programa se cierre frente al usuario.
            Mensajes.Error(_contexto.Salida, $"La operación no se pudo completar: {Mensajes.DescribirError(error)}");
        }
    }
}
