using Busqueda.Core.Experimentos;

namespace Busqueda.Tests;

/// <summary>Pruebas del generador de claves, el experimento, los valores teóricos y la exportación.</summary>
public class ExperimentosTests
{
    /// <summary>CP-43: datos distintos; existentes dentro de los datos; inexistentes fuera; reproducible.</summary>
    [Fact(DisplayName = "CP-43 Generador de claves")]
    public void Generador_CumpleSusGarantias()
    {
        ConjuntoDePrueba conjunto = new GeneradorDeClaves(7).Generar(5_000, 300, 300);
        int[] datos = conjunto.Datos;

        Assert.Equal(5_000, datos.Distinct().Count());
        Assert.All(conjunto.ClavesExistentes, clave => Assert.Contains(clave, datos));
        Assert.All(conjunto.ClavesInexistentes, clave => Assert.DoesNotContain(clave, datos));
        Assert.Equal(conjunto.Datos, new GeneradorDeClaves(7).Generar(5_000, 300, 300).Datos);
    }

    /// <summary>CP-44: un conjunto de 0 datos se rechaza.</summary>
    [Fact(DisplayName = "CP-44 Generador con cantidad 0")]
    public void Generador_CantidadCero_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GeneradorDeClaves().Generar(0, 1, 1));
    }

    /// <summary>CP-45: un experimento pequeño produce 9 técnicas × 2 tamaños × 2 tipos de resultados, todos correctos.</summary>
    [Fact(DisplayName = "CP-45 Experimento pequeño completo")]
    public void Experimento_TodasLasBusquedasCorrectas()
    {
        var configuracion = new ConfiguracionDelExperimento([50, 500], 30, 30, Semilla: 3);

        IReadOnlyList<ResultadoDeExperimento> resultados = new Experimento(configuracion, CatalogoDeEstrategias.Crear).Ejecutar();

        Assert.Equal(9 * 2 * 2, resultados.Count);
        Assert.All(resultados, resultado => Assert.True(resultado.TodasCorrectas, resultado.Tecnica));
    }

    /// <summary>CP-46: la secuencial fallida revisa exactamente N posiciones y la binaria fallida a lo más ⌊log2 N⌋ + 1.</summary>
    [Fact(DisplayName = "CP-46 Iteraciones medidas en el experimento")]
    public void Experimento_IteracionesDeBusquedasFallidas()
    {
        var configuracion = new ConfiguracionDelExperimento([1_000], 10, 50, Semilla: 5);

        IReadOnlyList<ResultadoDeExperimento> resultados = new Experimento(configuracion, CatalogoDeEstrategias.Crear).Ejecutar();
        ResultadoDeExperimento secuencial = resultados.Single(r => r.Tecnica == "Secuencial" && !r.Exitosa);
        ResultadoDeExperimento binaria = resultados.Single(r => r.Tecnica == "Binaria" && !r.Exitosa);

        Assert.Equal(1_000, secuencial.IteracionesPromedio);
        Assert.InRange(binaria.IteracionesMaximas, 9, 10);
    }

    /// <summary>CP-47: los valores teóricos coinciden con las fórmulas.</summary>
    [Fact(DisplayName = "CP-47 Valores teóricos")]
    public void ValoresTeoricos_CoincidenConLasFormulas()
    {
        Assert.Equal(500.5, new EstrategiaSecuencial().IteracionesTeoricas(1_000, exitosa: true));
        Assert.Equal(Math.Log2(1_024), new EstrategiaBinaria().IteracionesTeoricas(1_023, exitosa: false), 10);
        Assert.Equal(1.25, new EstrategiaHash(usaEncadenamiento: true, 0.5).IteracionesTeoricas(1, exitosa: true), 10);
        Assert.Equal(1.5, new EstrategiaHash(usaEncadenamiento: false, 0.5).IteracionesTeoricas(1, exitosa: true), 10);
        Assert.Equal(2.5, new EstrategiaHash(usaEncadenamiento: false, 0.5).IteracionesTeoricas(1, exitosa: false), 10);
    }

    /// <summary>CP-48: un α fuera de rango para sondeo lineal se rechaza.</summary>
    [Fact(DisplayName = "CP-48 Factor de carga inválido en la estrategia")]
    public void EstrategiaHash_FactorInvalido_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new EstrategiaHash(usaEncadenamiento: false, 0.99));
    }

    /// <summary>CP-49: con claves múltiplos de 100 y m = 10 000 solo se usan 100 cubetas; con m primo no hay colisiones.</summary>
    [Fact(DisplayName = "CP-49 Experimento de colisiones")]
    public void Colisiones_CapacidadNoPrimaConPatron()
    {
        IReadOnlyList<ResultadoDeColisiones> resultados = new ExperimentoDeColisiones().Ejecutar();
        ResultadoDeColisiones noPrima = resultados.Single(r => r.Claves.StartsWith("Múltiplos") && r.Dispersion.StartsWith("División") && !r.CapacidadEsPrima);
        ResultadoDeColisiones prima = resultados.Single(r => r.Claves.StartsWith("Múltiplos") && r.Dispersion.StartsWith("División") && r.CapacidadEsPrima);

        Assert.Equal(100, noPrima.Estadisticas.CubetasOcupadas);
        Assert.Equal(100, noPrima.Estadisticas.LongitudMaxima);
        Assert.Equal(0, prima.Estadisticas.Colisiones);
    }

    /// <summary>CP-50: el CSV tiene encabezado, punto decimal y el factor de carga vacío para los arreglos.</summary>
    [Fact(DisplayName = "CP-50 Exportación a CSV")]
    public void Exportador_GeneraElCsv()
    {
        var resultado = new ResultadoDeExperimento("Binaria", 1_000, double.NaN, true, 10, 17.5, 9.25, 10, 8.97, 48.5, 0.125, true);

        string[] lineas = ExportadorCsv.ConvertirBusquedas([resultado]).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExportadorCsv.EncabezadoDeBusquedas, lineas[0]);
        Assert.Equal("Binaria,1000,,exitosa,10,17.5000,9.2500,10,8.9700,48.50,0.1250,si", lineas[1]);
    }
}
