using Busqueda.Core.Arreglos;
using Busqueda.Core.Comun;
using Busqueda.Tests.Soporte;

namespace Busqueda.Tests;

/// <summary>Pruebas de la búsqueda secuencial, la secuencial con corte, la binaria y el arreglo ordenado.</summary>
public class BusquedasEnArreglosTests
{
    private readonly BusquedaSecuencial<int> _secuencial = new();
    private readonly BusquedaSecuencialOrdenada<int> _conCorte = new();
    private readonly BusquedaBinaria<int> _binaria = new();

    // ----- Búsqueda secuencial -----

    /// <summary>CP-01: en un arreglo vacío no se encuentra nada y no hay iteraciones.</summary>
    [Fact(DisplayName = "CP-01 Secuencial en arreglo vacío")]
    public void Secuencial_ArregloVacio_NoEncuentra()
    {
        ResultadoDeBusqueda resultado = _secuencial.Buscar([], 5);

        Assert.False(resultado.Encontrado);
        Assert.Equal(ResultadoDeBusqueda.PosicionNoEncontrada, resultado.Posicion);
        Assert.Equal(0, resultado.Iteraciones);
    }

    /// <summary>CP-02: mejor caso, la clave está en la primera posición (1 comparación).</summary>
    [Fact(DisplayName = "CP-02 Secuencial, mejor caso")]
    public void Secuencial_ClaveAlInicio_UnaComparacion()
    {
        ResultadoDeBusqueda resultado = _secuencial.Buscar([7, 3, 9], 7);

        Assert.Equal(0, resultado.Posicion);
        Assert.Equal(1, resultado.Comparaciones);
    }

    /// <summary>CP-03: la clave en la última posición cuesta n comparaciones.</summary>
    [Fact(DisplayName = "CP-03 Secuencial, clave al final")]
    public void Secuencial_ClaveAlFinal_NComparaciones()
    {
        int[] datos = Enumerable.Range(0, 1_000).ToArray();

        ResultadoDeBusqueda resultado = _secuencial.Buscar(datos, 999);

        Assert.Equal(999, resultado.Posicion);
        Assert.Equal(1_000, resultado.Comparaciones);
    }

    /// <summary>CP-04: peor caso, la clave no existe (n comparaciones).</summary>
    [Fact(DisplayName = "CP-04 Secuencial, clave inexistente")]
    public void Secuencial_ClaveInexistente_NComparaciones()
    {
        int[] datos = Enumerable.Range(0, 1_000).ToArray();

        ResultadoDeBusqueda resultado = _secuencial.Buscar(datos, -1);

        Assert.False(resultado.Encontrado);
        Assert.Equal(1_000, resultado.Comparaciones);
        Assert.Equal(1_000, resultado.Iteraciones);
    }

    /// <summary>CP-05: con repetidos devuelve la primera aparición.</summary>
    [Fact(DisplayName = "CP-05 Secuencial, primera aparición")]
    public void Secuencial_Repetidos_DevuelvePrimeraAparicion()
    {
        Assert.Equal(1, _secuencial.Buscar([4, 8, 2, 8], 8).Posicion);
    }

    /// <summary>CP-06: datos nulos se rechazan.</summary>
    [Fact(DisplayName = "CP-06 Secuencial, datos nulos")]
    public void Secuencial_DatosNulos_LanzaExcepcion()
    {
        Assert.Throws<ArgumentNullException>(() => _secuencial.Buscar(null!, 1));
    }

    /// <summary>CP-07: es genérica: funciona con cadenas, incluso con elementos nulos.</summary>
    [Fact(DisplayName = "CP-07 Secuencial genérica con cadenas")]
    public void Secuencial_ConCadenas_Funciona()
    {
        ResultadoDeBusqueda resultado = new BusquedaSecuencial<string?>().Buscar(["a", null, "b"], "b");

        Assert.Equal(2, resultado.Posicion);
    }

    // ----- Arreglo ordenado (prerrequisito) -----

    /// <summary>CP-08: OrdenarCopia ordena sin modificar el arreglo original.</summary>
    [Fact(DisplayName = "CP-08 Ordenar una copia")]
    public void ArregloOrdenado_OrdenarCopia_NoModificaOriginal()
    {
        int[] original = [5, 1, 4];

        ArregloOrdenado<int> ordenado = ArregloOrdenado<int>.OrdenarCopia(original);

        Assert.Equal(new[] { 5, 1, 4 }, original);
        Assert.Equal(new[] { 1, 4, 5 }, ordenado.ACopia());
    }

    /// <summary>CP-09: acepta datos ordenados con repetidos.</summary>
    [Fact(DisplayName = "CP-09 Datos ya ordenados con repetidos")]
    public void ArregloOrdenado_DatosOrdenados_SeAceptan()
    {
        Assert.Equal(4, ArregloOrdenado<int>.DesdeDatosOrdenados([1, 2, 2, 3]).Longitud);
    }

    /// <summary>CP-10: rechaza datos desordenados que se presentan como ordenados.</summary>
    [Fact(DisplayName = "CP-10 Datos desordenados se rechazan")]
    public void ArregloOrdenado_DatosDesordenados_LanzaExcepcion()
    {
        var error = Assert.Throws<InvalidOperationException>(() => ArregloOrdenado<int>.DesdeDatosOrdenados([1, 5, 3]));

        Assert.Contains("no están ordenados", error.Message);
    }

    // ----- Secuencial con corte -----

    /// <summary>CP-11: se detiene en el primer elemento mayor que la clave.</summary>
    [Fact(DisplayName = "CP-11 Secuencial con corte se detiene")]
    public void ConCorte_SeDetieneEnElPrimerMayor()
    {
        ResultadoDeBusqueda resultado = _conCorte.Buscar(ArregloOrdenado<int>.DesdeDatosOrdenados([1, 3, 5, 7, 9]), 4);

        Assert.False(resultado.Encontrado);
        Assert.Equal(3, resultado.Iteraciones);
    }

    /// <summary>CP-12: si la clave es mayor que todas, recorre los n elementos.</summary>
    [Fact(DisplayName = "CP-12 Secuencial con corte, clave mayor que todas")]
    public void ConCorte_ClaveMayorQueTodas_RecorreTodo()
    {
        ResultadoDeBusqueda resultado = _conCorte.Buscar(ArregloOrdenado<int>.DesdeDatosOrdenados([1, 3, 5]), 10);

        Assert.False(resultado.Encontrado);
        Assert.Equal(3, resultado.Iteraciones);
    }

    // ----- Búsqueda binaria -----

    /// <summary>CP-13: encuentra cada elemento en arreglos de 1 a 64 elementos.</summary>
    [Fact(DisplayName = "CP-13 Binaria encuentra todos los elementos")]
    public void Binaria_EncuentraCadaElemento()
    {
        for (int tamano = 1; tamano <= 64; tamano++)
        {
            ArregloOrdenado<int> datos = ArregloOrdenado<int>.DesdeDatosOrdenados(Enumerable.Range(0, tamano).Select(valor => valor * 2));
            for (int indice = 0; indice < tamano; indice++)
            {
                ResultadoDeBusqueda resultado = _binaria.Buscar(datos, indice * 2);
                Assert.True(resultado.Encontrado, $"n = {tamano}, clave = {indice * 2}");
                Assert.Equal(indice, resultado.Posicion);
            }
        }
    }

    /// <summary>CP-14: no encuentra claves menores, mayores ni intermedias (impares entre pares).</summary>
    [Fact(DisplayName = "CP-14 Binaria con claves inexistentes")]
    public void Binaria_ClavesInexistentes_NoSeEncuentran()
    {
        for (int tamano = 0; tamano <= 64; tamano++)
        {
            ArregloOrdenado<int> datos = ArregloOrdenado<int>.DesdeDatosOrdenados(Enumerable.Range(0, tamano).Select(valor => valor * 2));
            for (int clave = -1; clave <= (tamano * 2) + 1; clave += 2)
            {
                Assert.False(_binaria.Buscar(datos, clave).Encontrado, $"n = {tamano}, clave = {clave}");
            }
        }
    }

    /// <summary>CP-15: con un millón de datos nunca pasa de ⌊log2 n⌋ + 1 = 20 iteraciones.</summary>
    [Fact(DisplayName = "CP-15 Binaria hace a lo más log2(n) + 1 iteraciones")]
    public void Binaria_IteracionesAcotadasPorLogaritmo()
    {
        const int Cantidad = 1_000_000;
        ArregloOrdenado<int> datos = ArregloOrdenado<int>.DesdeDatosOrdenados(Enumerable.Range(0, Cantidad));
        int limite = (int)Math.Floor(Math.Log2(Cantidad)) + 1;

        for (int clave = -1; clave <= Cantidad; clave += 997)
        {
            Assert.InRange(_binaria.Buscar(datos, clave).Iteraciones, 1, limite);
        }
    }

    /// <summary>CP-16: dos comparaciones por iteración: exitosa 2i − 1, fallida 2i.</summary>
    [Fact(DisplayName = "CP-16 Binaria: relación comparaciones-iteraciones")]
    public void Binaria_ComparacionesSonDosPorIteracion()
    {
        ArregloOrdenado<int> datos = ArregloOrdenado<int>.DesdeDatosOrdenados(Enumerable.Range(0, 100));

        ResultadoDeBusqueda exitosa = _binaria.Buscar(datos, 37);
        ResultadoDeBusqueda fallida = _binaria.Buscar(datos, 1_000);

        Assert.Equal((2 * exitosa.Iteraciones) - 1, exitosa.Comparaciones);
        Assert.Equal(2 * fallida.Iteraciones, fallida.Comparaciones);
    }

    /// <summary>CP-17: mejor caso, la clave está en el centro (1 iteración).</summary>
    [Fact(DisplayName = "CP-17 Binaria, mejor caso")]
    public void Binaria_ClaveEnElCentro_UnaIteracion()
    {
        ResultadoDeBusqueda resultado = _binaria.Buscar(ArregloOrdenado<int>.DesdeDatosOrdenados([1, 2, 3, 4, 5]), 3);

        Assert.Equal(1, resultado.Iteraciones);
    }

    /// <summary>CP-18: en un arreglo vacío no hay iteraciones.</summary>
    [Fact(DisplayName = "CP-18 Binaria en arreglo vacío")]
    public void Binaria_ArregloVacio_CeroIteraciones()
    {
        ResultadoDeBusqueda resultado = _binaria.Buscar(ArregloOrdenado<int>.OrdenarCopia([]), 1);

        Assert.False(resultado.Encontrado);
        Assert.Equal(0, resultado.Iteraciones);
    }

    /// <summary>CP-19: funciona con los extremos de int.</summary>
    [Fact(DisplayName = "CP-19 Binaria con extremos de int")]
    public void Binaria_ExtremosDeInt_SeEncuentran()
    {
        ArregloOrdenado<int> datos = ArregloOrdenado<int>.OrdenarCopia([int.MaxValue, 0, int.MinValue, -5, 5]);

        Assert.Equal(0, _binaria.Buscar(datos, int.MinValue).Posicion);
        Assert.Equal(4, _binaria.Buscar(datos, int.MaxValue).Posicion);
    }

    /// <summary>CP-20: el observador recibe una notificación por iteración, numeradas desde 1.</summary>
    [Fact(DisplayName = "CP-20 Observador de la búsqueda binaria")]
    public void Binaria_ObservadorRecibeCadaIteracion()
    {
        var observador = new ObservadorQueRegistra();
        ArregloOrdenado<int> datos = ArregloOrdenado<int>.DesdeDatosOrdenados(Enumerable.Range(0, 50));

        ResultadoDeBusqueda resultado = _binaria.Buscar(datos, 3, observador);

        Assert.Equal(Enumerable.Range(1, (int)resultado.Iteraciones).ToList(), observador.Iteraciones);
    }
}
