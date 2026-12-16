using Busqueda.Consola.Interfaz;
using Busqueda.Core.Comun;
using Busqueda.Core.Dispersion;

namespace Busqueda.Consola.Opciones;

/// <summary>
/// Permite construir una tabla hash pequeña y experimentar con ella: insertar, buscar con
/// traza, eliminar, dibujarla y ver sus colisiones.
/// </summary>
internal sealed class OpcionTablaHashInteractiva : IOpcionDeMenu
{
    private const int CapacidadMinima = 1;
    private const int CapacidadMaxima = 97;
    private const int MaximoDeClavesPorCaptura = 30;
    private const int MetodoEncadenamiento = 1;
    private const int MetodoSondeoLineal = 2;
    private const int FuncionDivision = 1;
    private const int FuncionMultiplicacion = 2;

    private const int AccionVolver = 0;
    private const int AccionInsertar = 1;
    private const int AccionBuscar = 2;
    private const int AccionEliminar = 3;
    private const int AccionMostrar = 4;
    private const int AccionEstadisticas = 5;

    private readonly ContextoDeConsola _contexto;
    private readonly VistaDeTablaHash _vistaDeTabla;
    private readonly ObservadorEnConsola _observador;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionTablaHashInteractiva(ContextoDeConsola contexto)
    {
        _contexto = contexto;
        _vistaDeTabla = new VistaDeTablaHash(contexto.Salida);
        _observador = new ObservadorEnConsola(contexto.Salida);
    }

    /// <inheritdoc />
    public string Titulo => "Tabla hash interactiva (insertar, buscar, eliminar y ver colisiones)";

    /// <inheritdoc />
    public void Ejecutar()
    {
        ITablaHash<int, int> tabla = CrearTabla();
        for (int accion = ElegirAccion(); accion != AccionVolver; accion = ElegirAccion())
        {
            EjecutarAccion(tabla, accion);
        }
    }

    /// <summary>Pide el método de resolución, la función de dispersión y la capacidad, y crea la tabla; avisa si la capacidad no es prima. O(√m) por la prueba de primalidad.</summary>
    /// <returns>La tabla vacía.</returns>
    private ITablaHash<int, int> CrearTabla()
    {
        _contexto.Salida.WriteLine($"  {MetodoEncadenamiento}. Encadenamiento (listas enlazadas)");
        _contexto.Salida.WriteLine($"  {MetodoSondeoLineal}. Direccionamiento abierto con sondeo lineal");
        int metodo = _contexto.Entrada.LeerEnteroEnRango("Método de resolución de colisiones: ", MetodoEncadenamiento, MetodoSondeoLineal);

        _contexto.Salida.WriteLine($"  {FuncionDivision}. División: h(k) = k mod m");
        _contexto.Salida.WriteLine($"  {FuncionMultiplicacion}. Multiplicación (Knuth)");
        int funcion = _contexto.Entrada.LeerEnteroEnRango("Función de dispersión: ", FuncionDivision, FuncionMultiplicacion);

        int capacidad = _contexto.Entrada.LeerEnteroEnRango(
            $"Número de cubetas m ({CapacidadMinima} a {CapacidadMaxima}; se recomienda un primo como 7, 11 o 13): ",
            CapacidadMinima, CapacidadMaxima);
        if (!NumerosPrimos.EsPrimo(capacidad))
        {
            Mensajes.Aviso(_contexto.Salida, $"{capacidad} no es primo; con el método de la división eso puede aumentar las colisiones.");
        }

        IFuncionDeDispersion<int> dispersion = funcion == FuncionDivision
            ? new DispersionPorDivision<int>()
            : new DispersionPorMultiplicacion<int>();
        return metodo == MetodoEncadenamiento
            ? new TablaHashEncadenada<int, int>(capacidad, dispersion)
            : new TablaHashSondeoLineal<int, int>(capacidad, dispersion);
    }

    /// <summary>Muestra las acciones disponibles y lee la elegida, validada. O(1).</summary>
    /// <returns>Número de la acción.</returns>
    private int ElegirAccion()
    {
        _contexto.Salida.WriteLine();
        _contexto.Salida.WriteLine($"  {AccionInsertar}. Insertar claves");
        _contexto.Salida.WriteLine($"  {AccionBuscar}. Buscar una clave (con traza)");
        _contexto.Salida.WriteLine($"  {AccionEliminar}. Eliminar una clave");
        _contexto.Salida.WriteLine($"  {AccionMostrar}. Mostrar la tabla");
        _contexto.Salida.WriteLine($"  {AccionEstadisticas}. Ver estadísticas de colisiones");
        _contexto.Salida.WriteLine($"  {AccionVolver}. Volver al menú principal");
        return _contexto.Entrada.LeerEnteroEnRango("Elige una acción: ", AccionVolver, AccionEstadisticas);
    }

    /// <summary>Despacha la acción elegida al método que la realiza. O(costo de la acción).</summary>
    /// <param name="tabla">Tabla sobre la que se trabaja.</param>
    /// <param name="accion">Acción elegida.</param>
    private void EjecutarAccion(ITablaHash<int, int> tabla, int accion)
    {
        switch (accion)
        {
            case AccionInsertar:
                Insertar(tabla);
                break;
            case AccionBuscar:
                Buscar(tabla);
                break;
            case AccionEliminar:
                Eliminar(tabla);
                break;
            case AccionMostrar:
                _vistaDeTabla.Mostrar(tabla);
                break;
            case AccionEstadisticas:
                _vistaDeTabla.MostrarEstadisticas(tabla.CalcularEstadisticas());
                break;
        }
    }

    /// <summary>Inserta las claves capturadas una por una, informa la cubeta de cada una y si hubo colisión o crecimiento. O(k) promedio, con k claves.</summary>
    /// <param name="tabla">Tabla destino.</param>
    private void Insertar(ITablaHash<int, int> tabla)
    {
        int[] claves = _contexto.Entrada.LeerListaDeEnteros(
            $"Claves a insertar (hasta {MaximoDeClavesPorCaptura}, separadas por espacios): ", MaximoDeClavesPorCaptura);
        foreach (int clave in claves)
        {
            int capacidadAntes = tabla.Capacidad;
            int cubeta = tabla.Dispersion.Calcular(clave, capacidadAntes);
            try
            {
                tabla.Insertar(clave, clave);
                Mensajes.Exito(_contexto.Salida, $"{clave} insertada; h({clave}) = {cubeta} con m = {capacidadAntes}.");
                AvisarSiCrecio(tabla, capacidadAntes);
            }
            catch (InvalidOperationException error)
            {
                Mensajes.Error(_contexto.Salida, error.Message);
            }
        }

        _vistaDeTabla.Mostrar(tabla);
    }

    /// <summary>Avisa si la última inserción hizo crecer la tabla. O(1).</summary>
    /// <param name="tabla">Tabla revisada.</param>
    /// <param name="capacidadAntes">Capacidad antes de insertar.</param>
    private void AvisarSiCrecio(ITablaHash<int, int> tabla, int capacidadAntes)
    {
        if (tabla.Capacidad != capacidadAntes)
        {
            Mensajes.Aviso(_contexto.Salida, $"El factor de carga superó su máximo: la tabla creció de {capacidadAntes} a {tabla.Capacidad} cubetas y todas las claves se reubicaron.");
        }
    }

    /// <summary>Busca una clave mostrando h(k) y la traza de cada nodo o casilla revisada. O(1) promedio.</summary>
    /// <param name="tabla">Tabla donde se busca.</param>
    private void Buscar(ITablaHash<int, int> tabla)
    {
        int clave = _contexto.Entrada.LeerEnteroEnRango("Clave a buscar: ", int.MinValue, int.MaxValue);
        _contexto.Salida.WriteLine($"  h({clave}) = {tabla.Dispersion.Calcular(clave, tabla.Capacidad)}");
        ResultadoDeBusqueda resultado = tabla.Buscar(clave, _observador);
        string trabajo = $"Comparaciones: {resultado.Comparaciones}, iteraciones: {resultado.Iteraciones}.";
        Mensajes.Exito(_contexto.Salida, resultado.Encontrado
            ? $"La clave {clave} está en la posición {resultado.Posicion} de la tabla. {trabajo}"
            : $"La clave {clave} no está en la tabla. {trabajo}");
    }

    /// <summary>Elimina una clave y muestra la tabla resultante. O(1) promedio.</summary>
    /// <param name="tabla">Tabla de la que se elimina.</param>
    private void Eliminar(ITablaHash<int, int> tabla)
    {
        int clave = _contexto.Entrada.LeerEnteroEnRango("Clave a eliminar: ", int.MinValue, int.MaxValue);
        if (tabla.Eliminar(clave))
        {
            Mensajes.Exito(_contexto.Salida, $"La clave {clave} se eliminó.");
            _vistaDeTabla.Mostrar(tabla);
        }
        else
        {
            Mensajes.Error(_contexto.Salida, $"La clave {clave} no está en la tabla; no se eliminó nada.");
        }
    }
}
