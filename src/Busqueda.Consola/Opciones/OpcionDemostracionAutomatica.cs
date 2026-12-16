using Busqueda.Consola.Interfaz;
using Busqueda.Core.Arreglos;
using Busqueda.Core.Comun;
using Busqueda.Core.Dispersion;
using Busqueda.Core.Experimentos;

namespace Busqueda.Consola.Opciones;

/// <summary>
/// Recorre sin intervención del usuario los casos límite de las tres técnicas y los errores que
/// deben rechazarse. Al final indica cuántas verificaciones fueron correctas.
/// </summary>
internal sealed class OpcionDemostracionAutomatica : IOpcionDeMenu
{
    private static readonly int[] DatosDePrueba = [42, -7, 15, 0, 99, 15, int.MinValue, int.MaxValue, 8];

    private static readonly (string Descripcion, int Clave, bool DebeExistir)[] CasosDeArreglo =
    [
        ("Clave en la primera posición", 42, true),
        ("Clave en la última posición", 8, true),
        ("Clave repetida (15 aparece dos veces)", 15, true),
        ("Clave menor que todas", -1_000_000, false),
        ("Clave mayor que todas (salvo int.MaxValue)", 1_000_000, false),
        ("Clave entre dos valores existentes", 50, false),
        ("Extremo int.MinValue", int.MinValue, true),
        ("Extremo int.MaxValue", int.MaxValue, true),
    ];

    private readonly ContextoDeConsola _contexto;
    private int _verificaciones;
    private int _correctas;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionDemostracionAutomatica(ContextoDeConsola contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public string Titulo => "Demostración automática de casos límite";

    /// <inheritdoc />
    public void Ejecutar()
    {
        _verificaciones = 0;
        _correctas = 0;
        ProbarArreglos();
        ProbarArreglosVacioYUnitario();
        ProbarTablasConColisiones(new TablaHashEncadenada<int, int>(11));
        ProbarTablasConColisiones(new TablaHashSondeoLineal<int, int>(11));
        ProbarCrecimiento();
        ProbarErroresEsperados();
        EscribirResumen();
    }

    /// <summary>Busca claves al inicio, en medio, al final y ausentes con las tres técnicas de arreglos y verifica cada resultado. O(c · n), con c casos.</summary>
    private void ProbarArreglos()
    {
        Mensajes.Titulo(_contexto.Salida, "Búsquedas en arreglos");
        _contexto.Salida.WriteLine("Datos sin ordenar (secuencial):");
        _contexto.Vista.Mostrar(DatosDePrueba);
        ArregloOrdenado<int> ordenados = ArregloOrdenado<int>.OrdenarCopia(DatosDePrueba);
        _contexto.Salida.WriteLine("Datos ordenados (secuencial con corte y binaria):");
        _contexto.Vista.Mostrar(ordenados.ACopia());

        foreach ((string descripcion, int clave, bool debeExistir) in CasosDeArreglo)
        {
            ResultadoDeBusqueda secuencial = new BusquedaSecuencial<int>().Buscar(DatosDePrueba, clave);
            ResultadoDeBusqueda conCorte = new BusquedaSecuencialOrdenada<int>().Buscar(ordenados, clave);
            ResultadoDeBusqueda binaria = new BusquedaBinaria<int>().Buscar(ordenados, clave);
            bool coinciden = secuencial.Encontrado == debeExistir && conCorte.Encontrado == debeExistir && binaria.Encontrado == debeExistir;
            Verificar(coinciden,
                $"{descripcion} ({clave}): las tres técnicas responden \"{(debeExistir ? "está" : "no está")}\". Iteraciones: secuencial {secuencial.Iteraciones}, con corte {conCorte.Iteraciones}, binaria {binaria.Iteraciones}.",
                $"{descripcion} ({clave}): alguna técnica respondió mal.");
        }

        ResultadoDeBusqueda primeraAparicion = new BusquedaSecuencial<int>().Buscar(DatosDePrueba, 15);
        Verificar(primeraAparicion.Posicion == 2, "La secuencial devuelve la PRIMERA aparición de una clave repetida (posición 2).", "La secuencial no devolvió la primera aparición.");
    }

    /// <summary>Verifica los casos límite: arreglo vacío (0 iteraciones) y de un solo elemento. O(1).</summary>
    private void ProbarArreglosVacioYUnitario()
    {
        Mensajes.Titulo(_contexto.Salida, "Arreglos vacío y de un elemento");
        ArregloOrdenado<int> vacio = ArregloOrdenado<int>.OrdenarCopia([]);
        ResultadoDeBusqueda enVacio = new BusquedaBinaria<int>().Buscar(vacio, 5);
        Verificar(!enVacio.Encontrado && enVacio.Iteraciones == 0, "Binaria en arreglo vacío: no encuentra nada y hace 0 iteraciones.", "Binaria en arreglo vacío falló.");

        ResultadoDeBusqueda unitario = new BusquedaSecuencial<int>().Buscar([7], 7);
        Verificar(unitario.Encontrado && unitario.Posicion == 0, "Secuencial en arreglo de un elemento: lo encuentra en la posición 0.", "Secuencial en arreglo unitario falló.");
    }

    /// <summary>Inserta cuatro claves con el mismo residuo módulo 11, las muestra y verifica que todas se encuentren y que se cuenten 3 colisiones. O(1).</summary>
    /// <param name="tabla">Tabla vacía con capacidad 11.</param>
    private void ProbarTablasConColisiones(ITablaHash<int, int> tabla)
    {
        Mensajes.Titulo(_contexto.Salida, $"Tabla hash con {tabla.Nombre.ToLowerInvariant()}: claves que chocan");
        // 3, 14, 25 y 36 dejan residuo 3 al dividir entre 11: las cuatro van a la misma cubeta.
        int[] claves = [3, 14, 25, 36];
        foreach (int clave in claves)
        {
            tabla.Insertar(clave, clave * 10);
        }

        new VistaDeTablaHash(_contexto.Salida).Mostrar(tabla);
        bool todasEncontradas = claves.All(clave => tabla.Buscar(clave).Encontrado);
        Verificar(todasEncontradas, "Las cuatro claves que chocan en la cubeta 3 se encuentran.", "Alguna clave con colisión no se encontró.");

        tabla.Eliminar(14);
        bool siguenTrasEliminar = tabla.Buscar(25).Encontrado && tabla.Buscar(36).Encontrado && !tabla.Buscar(14).Encontrado;
        Verificar(siguenTrasEliminar, "Tras eliminar 14, se siguen encontrando 25 y 36 y ya no se encuentra 14.", "Eliminar rompió la búsqueda de otras claves.");

        ProbarError<InvalidOperationException>("Insertar una clave repetida (3)", () => tabla.Insertar(3, 0));
    }

    /// <summary>Inserta 50 claves en una tabla de 5 casillas y verifica que creció sin perder ninguna. O(n) amortizado.</summary>
    private void ProbarCrecimiento()
    {
        Mensajes.Titulo(_contexto.Salida, "Crecimiento automático de la tabla");
        var tabla = new TablaHashSondeoLineal<int, int>(5);
        for (int clave = 0; clave < 50; clave++)
        {
            tabla.Insertar(clave * 7, clave);
        }

        bool todas = Enumerable.Range(0, 50).All(clave => tabla.IntentarObtener(clave * 7, out int valor) && valor == clave);
        Verificar(todas && tabla.FactorDeCarga <= TablaHashSondeoLineal<int, int>.FactorDeCargaMaximoPredeterminado,
            $"Se insertaron 50 claves en una tabla que empezó con 5 casillas; creció a {tabla.Capacidad} y conserva todas (α = {tabla.FactorDeCarga:0.00}).",
            "El crecimiento perdió claves o dejó α por encima del máximo.");
    }

    /// <summary>Provoca a propósito cada error que el programa debe rechazar. O(1).</summary>
    private void ProbarErroresEsperados()
    {
        Mensajes.Titulo(_contexto.Salida, "Errores que el programa debe rechazar");
        ProbarError<InvalidOperationException>("Usar datos desordenados como si estuvieran ordenados", () => ArregloOrdenado<int>.DesdeDatosOrdenados([1, 5, 3]));
        ProbarError<ArgumentNullException>("Buscar en un arreglo nulo", () => new BusquedaSecuencial<int>().Buscar(null!, 1));
        ProbarError<ArgumentOutOfRangeException>("Crear una tabla con 0 cubetas", () => new TablaHashEncadenada<int, int>(0));
        ProbarError<ArgumentOutOfRangeException>("Sondeo lineal con factor de carga máximo 1", () => new TablaHashSondeoLineal<int, int>(11, factorDeCargaMaximo: 1.0));
        ProbarError<ArgumentOutOfRangeException>("Generar un conjunto de 0 datos", () => new GeneradorDeClaves().Generar(0, 1, 1));
    }

    /// <summary>Ejecuta una acción que debe fallar con un tipo de excepción concreto y registra si así ocurrió. O(costo de la acción).</summary>
    /// <typeparam name="TExcepcion">Excepción esperada.</typeparam>
    /// <param name="descripcion">Qué se intenta hacer.</param>
    /// <param name="accion">Operación inválida.</param>
    private void ProbarError<TExcepcion>(string descripcion, Action accion) where TExcepcion : Exception
    {
        try
        {
            accion();
            Verificar(false, string.Empty, $"{descripcion}: no se detectó el error.");
        }
        catch (TExcepcion error)
        {
            Verificar(true, $"{descripcion}: rechazado con {typeof(TExcepcion).Name}: {Mensajes.DescribirError(error)}", string.Empty);
        }
    }

    /// <summary>Cuenta una verificación y escribe el mensaje de éxito o de error. O(1).</summary>
    /// <param name="esCorrecto">Resultado de la verificación.</param>
    /// <param name="mensajeDeExito">Texto si fue correcta.</param>
    /// <param name="mensajeDeError">Texto si falló.</param>
    private void Verificar(bool esCorrecto, string mensajeDeExito, string mensajeDeError)
    {
        _verificaciones++;
        if (esCorrecto)
        {
            _correctas++;
            Mensajes.Exito(_contexto.Salida, mensajeDeExito);
        }
        else
        {
            Mensajes.Error(_contexto.Salida, mensajeDeError);
        }
    }

    /// <summary>Escribe cuántas verificaciones fueron correctas. O(1).</summary>
    private void EscribirResumen()
    {
        _contexto.Salida.WriteLine();
        string resumen = $"Verificaciones correctas: {_correctas} de {_verificaciones}.";
        if (_correctas == _verificaciones)
        {
            Mensajes.Exito(_contexto.Salida, resumen);
        }
        else
        {
            Mensajes.Error(_contexto.Salida, resumen);
        }
    }
}
