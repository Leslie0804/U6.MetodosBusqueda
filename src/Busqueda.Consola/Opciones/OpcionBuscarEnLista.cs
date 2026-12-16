using Busqueda.Consola.Interfaz;
using Busqueda.Core.Arreglos;
using Busqueda.Core.Comun;

namespace Busqueda.Consola.Opciones;

/// <summary>
/// El usuario escribe una lista y una clave, elige la técnica y ve cada iteración de la búsqueda.
/// Para las técnicas que exigen orden previo, se muestran los datos antes y después de ordenar.
/// </summary>
internal sealed class OpcionBuscarEnLista : IOpcionDeMenu
{
    private const int MaximoDeElementos = 30;
    private const int TecnicaSecuencial = 1;
    private const int TecnicaSecuencialConCorte = 2;
    private const int TecnicaBinaria = 3;

    private readonly ContextoDeConsola _contexto;
    private readonly ObservadorEnConsola _observador;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionBuscarEnLista(ContextoDeConsola contexto)
    {
        _contexto = contexto;
        _observador = new ObservadorEnConsola(contexto.Salida);
    }

    /// <inheritdoc />
    public string Titulo => "Buscar en una lista con traza paso a paso (secuencial o binaria)";

    /// <inheritdoc />
    public void Ejecutar()
    {
        int tecnica = ElegirTecnica();
        int[] datos = _contexto.Entrada.LeerListaDeEnteros(
            $"Escribe hasta {MaximoDeElementos} números separados por espacios: ", MaximoDeElementos);
        int clave = _contexto.Entrada.LeerEnteroEnRango("Clave que quieres buscar: ", int.MinValue, int.MaxValue);

        _contexto.Salida.WriteLine("Datos escritos:");
        _contexto.Vista.Mostrar(datos);

        ResultadoDeBusqueda resultado = tecnica == TecnicaSecuencial
            ? BuscarSinOrden(datos, clave)
            : BuscarEnDatosOrdenados(datos, clave, tecnica);
        InformarResultado(clave, resultado);
    }

    /// <summary>Muestra las tres técnicas y lee la elegida, validada. O(1).</summary>
    /// <returns>Número de la técnica.</returns>
    private int ElegirTecnica()
    {
        _contexto.Salida.WriteLine($"  {TecnicaSecuencial}. Secuencial (no necesita orden)");
        _contexto.Salida.WriteLine($"  {TecnicaSecuencialConCorte}. Secuencial con corte (necesita datos ordenados)");
        _contexto.Salida.WriteLine($"  {TecnicaBinaria}. Binaria (necesita datos ordenados)");
        return _contexto.Entrada.LeerEnteroEnRango("Elige la técnica: ", TecnicaSecuencial, TecnicaBinaria);
    }

    /// <summary>Búsqueda secuencial sobre los datos tal como se escribieron, con traza. O(n).</summary>
    /// <param name="datos">Datos del usuario.</param>
    /// <param name="clave">Clave buscada.</param>
    /// <returns>Resultado de la búsqueda.</returns>
    private ResultadoDeBusqueda BuscarSinOrden(int[] datos, int clave)
    {
        _contexto.Salida.WriteLine("Traza de la búsqueda secuencial:");
        return new BusquedaSecuencial<int>().Buscar(datos, clave, _observador);
    }

    /// <summary>Cumple el prerrequisito (ordena una copia), la muestra y busca con la técnica elegida. O(n log n) por el ordenamiento; la búsqueda es O(log n) o O(n).</summary>
    /// <param name="datos">Datos del usuario.</param>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="tecnica">Secuencial con corte o binaria.</param>
    /// <returns>Resultado; la posición se refiere al arreglo ordenado.</returns>
    private ResultadoDeBusqueda BuscarEnDatosOrdenados(int[] datos, int clave, int tecnica)
    {
        // Prerrequisito de estas técnicas: se ordena una copia y se muestra, porque las
        // posiciones del resultado se refieren al arreglo ordenado.
        ArregloOrdenado<int> ordenados = ArregloOrdenado<int>.OrdenarCopia(datos);
        _contexto.Salida.WriteLine("Datos ordenados (prerrequisito de esta técnica):");
        _contexto.Vista.Mostrar(ordenados.ACopia());

        if (tecnica == TecnicaBinaria)
        {
            _contexto.Salida.WriteLine("Traza de la búsqueda binaria:");
            return new BusquedaBinaria<int>().Buscar(ordenados, clave, _observador);
        }

        _contexto.Salida.WriteLine("Traza de la búsqueda secuencial con corte:");
        return new BusquedaSecuencialOrdenada<int>().Buscar(ordenados, clave, _observador);
    }

    /// <summary>Escribe si se encontró la clave, dónde, y cuántas comparaciones e iteraciones costó. O(1).</summary>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="resultado">Resultado de la búsqueda.</param>
    private void InformarResultado(int clave, ResultadoDeBusqueda resultado)
    {
        string trabajo = $"Comparaciones: {resultado.Comparaciones}, iteraciones: {resultado.Iteraciones}.";
        string texto = resultado.Encontrado
            ? $"La clave {clave} está en la posición {resultado.Posicion}. {trabajo}"
            : $"La clave {clave} no está en los datos. {trabajo}";
        Mensajes.Exito(_contexto.Salida, $"Búsqueda terminada. {texto}");
    }
}
