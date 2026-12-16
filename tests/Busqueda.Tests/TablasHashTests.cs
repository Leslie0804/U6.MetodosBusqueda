using Busqueda.Core.Comun;
using Busqueda.Core.Dispersion;
using Busqueda.Tests.Soporte;

namespace Busqueda.Tests;

/// <summary>Pruebas de las funciones de dispersión y de las dos tablas hash.</summary>
public class TablasHashTests
{
    // ----- Funciones de dispersión y números primos -----

    /// <summary>CP-21: la división siempre da un índice entre 0 y m − 1, incluso con negativos.</summary>
    [Theory(DisplayName = "CP-21 División dentro del rango")]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    [InlineData(123_456)]
    public void Division_SiempreDentroDelRango(int clave)
    {
        Assert.InRange(new DispersionPorDivision<int>().Calcular(clave, 11), 0, 10);
    }

    /// <summary>CP-22: para claves positivas es exactamente k mod m.</summary>
    [Fact(DisplayName = "CP-22 División es k mod m")]
    public void Division_EsElResiduo()
    {
        Assert.Equal(3, new DispersionPorDivision<int>().Calcular(25, 11));
    }

    /// <summary>CP-23: la multiplicación siempre da un índice entre 0 y m − 1.</summary>
    [Fact(DisplayName = "CP-23 Multiplicación dentro del rango")]
    public void Multiplicacion_SiempreDentroDelRango()
    {
        var dispersion = new DispersionPorMultiplicacion<int>();
        foreach (int clave in Tablas.ClavesDistintas(1_000).Append(int.MinValue).Append(int.MaxValue))
        {
            Assert.InRange(dispersion.Calcular(clave, 1_000), 0, 999);
        }
    }

    /// <summary>CP-24: reconoce primos y calcula el siguiente primo.</summary>
    [Fact(DisplayName = "CP-24 Números primos")]
    public void Primos_SeReconocenYCalculan()
    {
        Assert.Equal(new[] { 2, 3, 11, 97, 7_919 }, new[] { 0, 1, 2, 3, 4, 9, 11, 97, 100, 7_919 }.Where(NumerosPrimos.EsPrimo).ToArray());
        Assert.Equal(10_007, NumerosPrimos.SiguientePrimo(10_000));
        Assert.Equal(2, NumerosPrimos.SiguientePrimo(0));
        Assert.Equal(11, NumerosPrimos.SiguientePrimo(11));
    }

    /// <summary>CP-25: un mínimo negativo se rechaza.</summary>
    [Fact(DisplayName = "CP-25 Siguiente primo de un negativo")]
    public void Primos_MinimoNegativo_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NumerosPrimos.SiguientePrimo(-1));
    }

    // ----- Comportamiento común de las dos tablas -----

    /// <summary>CP-26: 1 000 claves insertadas se encuentran y las inexistentes no.</summary>
    [Theory(DisplayName = "CP-26 Insertar y buscar mil claves")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void InsertarYBuscar_MilClaves(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo);
        int[] claves = Tablas.ClavesDistintas(1_000);
        foreach (int clave in claves)
        {
            tabla.Insertar(clave, -clave);
        }

        Assert.Equal(1_000, tabla.Cantidad);
        Assert.All(claves, clave => Assert.True(tabla.Buscar(clave).Encontrado));
        Assert.False(tabla.Buscar(5_000_000).Encontrado);
    }

    /// <summary>CP-27: IntentarObtener devuelve el valor asociado.</summary>
    [Theory(DisplayName = "CP-27 Obtener el valor asociado")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void IntentarObtener_DevuelveElValor(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo);
        tabla.Insertar(42, 4_200);

        Assert.True(tabla.IntentarObtener(42, out int valor));
        Assert.Equal(4_200, valor);
        Assert.False(tabla.IntentarObtener(43, out _));
    }

    /// <summary>CP-28: una clave repetida se rechaza.</summary>
    [Theory(DisplayName = "CP-28 Clave repetida")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void ClaveRepetida_LanzaExcepcion(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo);
        tabla.Insertar(7, 1);

        Assert.Throws<InvalidOperationException>(() => tabla.Insertar(7, 2));
    }

    /// <summary>CP-29: eliminar una clave existente la quita y reduce la cantidad.</summary>
    [Theory(DisplayName = "CP-29 Eliminar una clave existente")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void Eliminar_ClaveExistente(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo);
        tabla.Insertar(5, 0);
        tabla.Insertar(6, 0);

        Assert.True(tabla.Eliminar(5));
        Assert.False(tabla.Buscar(5).Encontrado);
        Assert.Equal(1, tabla.Cantidad);
    }

    /// <summary>CP-30: eliminar una clave inexistente devuelve false.</summary>
    [Theory(DisplayName = "CP-30 Eliminar una clave inexistente")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void Eliminar_ClaveInexistente(string tipo)
    {
        Assert.False(Tablas.Crear(tipo).Eliminar(99));
    }

    /// <summary>CP-31: cuatro claves con el mismo residuo módulo 11 producen 3 colisiones y una secuencia de 4.</summary>
    [Theory(DisplayName = "CP-31 Colisiones forzadas")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void ColisionesForzadas_SeResuelven(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo);
        int[] claves = [3, 14, 25, 36];
        foreach (int clave in claves)
        {
            tabla.Insertar(clave, clave);
        }

        EstadisticasDeTabla estadisticas = tabla.CalcularEstadisticas();

        Assert.All(claves, clave => Assert.True(tabla.Buscar(clave).Encontrado));
        Assert.Equal(3, estadisticas.Colisiones);
        Assert.Equal(4, estadisticas.LongitudMaxima);
    }

    /// <summary>CP-32: eliminar una clave intermedia no impide encontrar las que siguen.</summary>
    [Theory(DisplayName = "CP-32 Eliminar en medio de una colisión")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void EliminarIntermedia_LasDemasSiguenAccesibles(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo);
        foreach (int clave in new[] { 3, 14, 25 })
        {
            tabla.Insertar(clave, clave);
        }

        tabla.Eliminar(14);

        Assert.True(tabla.Buscar(3).Encontrado);
        Assert.True(tabla.Buscar(25).Encontrado);
        Assert.False(tabla.Buscar(14).Encontrado);
    }

    /// <summary>CP-33: la tabla crece sola y no pierde claves.</summary>
    [Theory(DisplayName = "CP-33 Crecimiento automático")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void Crecimiento_ConservaTodasLasClaves(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo, capacidad: 3);
        for (int clave = 0; clave < 500; clave++)
        {
            tabla.Insertar(clave, clave);
        }

        Assert.True(tabla.Capacidad > 3);
        Assert.True(tabla.FactorDeCarga <= 1.0);
        Assert.All(Enumerable.Range(0, 500), clave => Assert.True(tabla.IntentarObtener(clave, out int valor) && valor == clave));
    }

    /// <summary>CP-34: claves negativas y extremos de int.</summary>
    [Theory(DisplayName = "CP-34 Claves negativas y extremos")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void ClavesNegativasYExtremos(string tipo)
    {
        ITablaHash<int, int> tabla = Tablas.Crear(tipo);
        int[] claves = [-1, -11, int.MinValue, int.MaxValue, 0];
        foreach (int clave in claves)
        {
            tabla.Insertar(clave, clave);
        }

        Assert.All(claves, clave => Assert.True(tabla.Buscar(clave).Encontrado));
    }

    /// <summary>CP-35: una capacidad de 0 se rechaza.</summary>
    [Theory(DisplayName = "CP-35 Capacidad inválida")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void CapacidadCero_LanzaExcepcion(string tipo)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Tablas.Crear(tipo, capacidad: 0));
    }

    /// <summary>CP-36: en una tabla vacía la búsqueda no hace comparaciones.</summary>
    [Theory(DisplayName = "CP-36 Búsqueda en tabla vacía")]
    [MemberData(nameof(Tablas.Tipos), MemberType = typeof(Tablas))]
    public void TablaVacia_SinComparaciones(string tipo)
    {
        ResultadoDeBusqueda resultado = Tablas.Crear(tipo).Buscar(8);

        Assert.False(resultado.Encontrado);
        Assert.Equal(0, resultado.Comparaciones);
    }

    // ----- Comportamiento propio de cada tabla -----

    /// <summary>CP-37: con encadenamiento se inserta al inicio: buscar la primera clave insertada recorre toda la cadena.</summary>
    [Fact(DisplayName = "CP-37 Encadenamiento inserta al inicio de la cadena")]
    public void Encadenamiento_InsertaAlInicio()
    {
        var tabla = new TablaHashEncadenada<int, int>(11);
        foreach (int clave in new[] { 3, 14, 25 })
        {
            tabla.Insertar(clave, clave);
        }

        Assert.Equal(3, tabla.Buscar(3).Iteraciones);
        Assert.Equal(1, tabla.Buscar(25).Iteraciones);
        Assert.Equal("25 -> 14 -> 3 -> null", tabla.DescribirCubetas()[3].Contenido);
    }

    /// <summary>CP-38: en sondeo lineal el factor máximo debe estar entre 0 y 1.</summary>
    [Theory(DisplayName = "CP-38 Factor máximo inválido en sondeo lineal")]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    public void SondeoLineal_FactorInvalido_LanzaExcepcion(double factor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TablaHashSondeoLineal<int, int>(11, factorDeCargaMaximo: factor));
    }

    /// <summary>CP-39: una inserción reutiliza la primera casilla borrada de su secuencia.</summary>
    [Fact(DisplayName = "CP-39 Sondeo lineal reutiliza casillas borradas")]
    public void SondeoLineal_ReutilizaCasillaBorrada()
    {
        var tabla = new TablaHashSondeoLineal<int, int>(11);
        tabla.Insertar(3, 0);
        tabla.Insertar(14, 0);
        tabla.Eliminar(3);

        tabla.Insertar(25, 0);

        Assert.StartsWith("25", tabla.DescribirCubetas()[3].Contenido);
    }

    /// <summary>CP-40: una búsqueda fallida se detiene en la primera casilla vacía.</summary>
    [Fact(DisplayName = "CP-40 Sondeo lineal se detiene en una casilla vacía")]
    public void SondeoLineal_BusquedaFallidaSeDetieneEnVacia()
    {
        var tabla = new TablaHashSondeoLineal<int, int>(11);
        tabla.Insertar(3, 0);
        tabla.Insertar(14, 0);

        ResultadoDeBusqueda resultado = tabla.Buscar(25);

        Assert.False(resultado.Encontrado);
        Assert.Equal(3, resultado.Iteraciones);
        Assert.Equal(2, resultado.Comparaciones);
    }

    /// <summary>CP-41: en encadenamiento el factor máximo debe ser positivo.</summary>
    [Fact(DisplayName = "CP-41 Factor máximo inválido en encadenamiento")]
    public void Encadenamiento_FactorInvalido_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TablaHashEncadenada<int, int>(11, factorDeCargaMaximo: 0));
    }

    /// <summary>CP-42: el sondeo es circular: después de la última casilla sigue la 0.</summary>
    [Fact(DisplayName = "CP-42 Sondeo lineal circular")]
    public void SondeoLineal_EsCircular()
    {
        var tabla = new TablaHashSondeoLineal<int, int>(11);
        tabla.Insertar(10, 0);
        tabla.Insertar(21, 0);

        ResultadoDeBusqueda resultado = tabla.Buscar(21);

        Assert.Equal(0, resultado.Posicion);
        Assert.Equal(2, resultado.Iteraciones);
    }
}
