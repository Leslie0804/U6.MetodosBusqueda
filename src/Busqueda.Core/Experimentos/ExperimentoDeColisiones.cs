using Busqueda.Core.Dispersion;

namespace Busqueda.Core.Experimentos;

/// <summary>
/// Muestra cuándo aparecen las colisiones: inserta 10 000 claves (aleatorias o múltiplos de 100)
/// en tablas con encadenamiento que usan división con m no primo, división con m primo y
/// multiplicación. Con claves múltiplos de 100 y m = 10 000, k mod m solo puede valer 0, 100,
/// 200…, así que únicamente se usan 100 de las 10 000 cubetas.
/// </summary>
public sealed class ExperimentoDeColisiones
{
    /// <summary>Número de claves insertadas.</summary>
    public const int CantidadDeClaves = 10_000;

    /// <summary>Separación entre claves con patrón.</summary>
    public const int PasoDelPatron = 100;

    /// <summary>Capacidad no prima (múltiplo de 100) que provoca el problema.</summary>
    public const int CapacidadNoPrima = 10_000;

    private const int ValorMaximoAleatorio = 1_000_000;

    private readonly int _semilla;

    /// <summary>Crea el experimento. O(1).</summary>
    /// <param name="semilla">Semilla para las claves aleatorias.</param>
    public ExperimentoDeColisiones(int semilla = GeneradorDeClaves.SemillaPredeterminada)
    {
        _semilla = semilla;
    }

    /// <summary>Ejecuta las seis combinaciones (2 tipos de clave × 3 tablas). O(n) por combinación.</summary>
    /// <returns>Un resultado por combinación.</returns>
    public IReadOnlyList<ResultadoDeColisiones> Ejecutar()
    {
        int capacidadPrima = NumerosPrimos.SiguientePrimo(CapacidadNoPrima);
        var juegosDeClaves = new (string Nombre, int[] Guardadas, int[] Ausentes)[]
        {
            ("Aleatorias", GenerarAleatorias(out int[] ausentesAleatorias), ausentesAleatorias),
            ($"Múltiplos de {PasoDelPatron}", GenerarConPatron(0), GenerarConPatron(CantidadDeClaves)),
        };

        var resultados = new List<ResultadoDeColisiones>();
        foreach ((string nombre, int[] guardadas, int[] ausentes) in juegosDeClaves)
        {
            resultados.Add(Medir(nombre, guardadas, ausentes, new DispersionPorDivision<int>(), CapacidadNoPrima));
            resultados.Add(Medir(nombre, guardadas, ausentes, new DispersionPorDivision<int>(), capacidadPrima));
            resultados.Add(Medir(nombre, guardadas, ausentes, new DispersionPorMultiplicacion<int>(), CapacidadNoPrima));
        }

        return resultados;
    }

    /// <summary>Inserta las claves en una tabla con encadenamiento de capacidad fija y mide cubetas ocupadas, colisiones, cadena máxima e iteraciones promedio. O(n) promedio.</summary>
    /// <param name="tipoDeClaves">Descripción del patrón de claves.</param>
    /// <param name="guardadas">Claves que se insertan.</param>
    /// <param name="ausentes">Claves que no están, para las búsquedas fallidas.</param>
    /// <param name="dispersion">Función de dispersión.</param>
    /// <param name="capacidad">Número fijo de cubetas.</param>
    /// <returns>Las estadísticas de la combinación.</returns>
    private static ResultadoDeColisiones Medir(string tipoDeClaves, int[] guardadas, int[] ausentes, IFuncionDeDispersion<int> dispersion, int capacidad)
    {
        // Factor máximo alto para que la tabla conserve exactamente la capacidad indicada.
        var tabla = new TablaHashEncadenada<int, int>(capacidad, dispersion, factorDeCargaMaximo: double.MaxValue);
        foreach (int clave in guardadas)
        {
            tabla.Insertar(clave, clave);
        }

        return new ResultadoDeColisiones(
            tipoDeClaves,
            dispersion.Nombre,
            capacidad,
            NumerosPrimos.EsPrimo(capacidad),
            tabla.CalcularEstadisticas(),
            PromediarIteraciones(tabla, guardadas),
            PromediarIteraciones(tabla, ausentes));
    }

    /// <summary>Busca cada clave y promedia los nodos revisados. O(b · (1 + α)) promedio, con b claves.</summary>
    /// <param name="tabla">Tabla donde se busca.</param>
    /// <param name="claves">Claves buscadas.</param>
    /// <returns>Iteraciones promedio por búsqueda.</returns>
    private static double PromediarIteraciones(TablaHashEncadenada<int, int> tabla, int[] claves)
    {
        long total = 0;
        foreach (int clave in claves)
        {
            total += tabla.Buscar(clave).Iteraciones;
        }

        return (double)total / claves.Length;
    }

    /// <summary>Genera 10 000 claves aleatorias distintas y otras tantas ausentes. O(n) esperado.</summary>
    /// <param name="ausentes">Claves que no se guardan.</param>
    /// <returns>Claves que se guardan.</returns>
    private int[] GenerarAleatorias(out int[] ausentes)
    {
        var aleatorio = new Random(_semilla);
        var presentes = new HashSet<int>();
        int[] guardadas = new int[CantidadDeClaves];
        for (int indice = 0; indice < CantidadDeClaves;)
        {
            int valor = aleatorio.Next(ValorMaximoAleatorio);
            if (presentes.Add(valor))
            {
                guardadas[indice++] = valor;
            }
        }

        ausentes = new int[CantidadDeClaves];
        for (int indice = 0; indice < CantidadDeClaves;)
        {
            int valor = aleatorio.Next(ValorMaximoAleatorio);
            if (!presentes.Contains(valor))
            {
                ausentes[indice++] = valor;
            }
        }

        return guardadas;
    }

    /// <summary>
    /// Claves 100·i, con i desde el desplazamiento indicado. Las ausentes siguen el mismo patrón
    /// (100·10 000, 100·10 001…), como ocurriría con las consultas reales de un sistema así. O(n).
    /// </summary>
    private static int[] GenerarConPatron(int desplazamiento)
    {
        int[] claves = new int[CantidadDeClaves];
        for (int indice = 0; indice < CantidadDeClaves; indice++)
        {
            claves[indice] = (desplazamiento + indice) * PasoDelPatron;
        }

        return claves;
    }
}
