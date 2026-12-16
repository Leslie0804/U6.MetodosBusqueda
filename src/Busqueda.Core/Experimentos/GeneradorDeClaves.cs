using Busqueda.Core.Comun;

namespace Busqueda.Core.Experimentos;

/// <summary>
/// Genera conjuntos de enteros aleatorios <b>distintos</b> (una tabla hash no admite claves
/// repetidas) y las claves que se buscarán. Usa una semilla fija para que el experimento se
/// pueda repetir con los mismos números.
/// </summary>
public sealed class GeneradorDeClaves
{
    /// <summary>Semilla predeterminada: los dígitos de la matrícula I25050555.</summary>
    public const int SemillaPredeterminada = 25050555;

    /// <summary>
    /// Los valores se toman de [0, 10·N): un rango diez veces mayor que N deja espacio para
    /// generar claves inexistentes que caen entre los datos, no solo fuera de ellos.
    /// </summary>
    public const int FactorDeRango = 10;

    private readonly int _semilla;

    /// <summary>Crea el generador. O(1).</summary>
    /// <param name="semilla">Semilla del generador pseudoaleatorio.</param>
    public GeneradorDeClaves(int semilla = SemillaPredeterminada)
    {
        _semilla = semilla;
    }

    /// <summary>Genera los datos y las claves de búsqueda. O(N + b) esperado.</summary>
    /// <param name="cantidad">N, número de datos distintos (al menos 1).</param>
    /// <param name="busquedasExitosas">Cuántas claves existentes se eligen.</param>
    /// <param name="busquedasFallidas">Cuántas claves inexistentes se generan.</param>
    /// <returns>El conjunto de prueba.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si alguna cantidad no es válida.</exception>
    public ConjuntoDePrueba Generar(int cantidad, int busquedasExitosas, int busquedasFallidas)
    {
        Validar.MayorOIgualA(cantidad, 1);
        Validar.MayorOIgualA(busquedasExitosas, 0);
        Validar.MayorOIgualA(busquedasFallidas, 0);

        var aleatorio = new Random(_semilla);
        int limite = checked(cantidad * FactorDeRango);
        var presentes = new HashSet<int>(cantidad);
        int[] datos = new int[cantidad];
        for (int indice = 0; indice < cantidad;)
        {
            int valor = aleatorio.Next(limite);
            // Add devuelve false si el valor ya estaba: así se garantiza que no haya repetidos.
            if (presentes.Add(valor))
            {
                datos[indice++] = valor;
            }
        }

        int[] existentes = new int[busquedasExitosas];
        for (int indice = 0; indice < busquedasExitosas; indice++)
        {
            existentes[indice] = datos[aleatorio.Next(cantidad)];
        }

        int[] inexistentes = new int[busquedasFallidas];
        for (int indice = 0; indice < busquedasFallidas;)
        {
            int valor = aleatorio.Next(limite);
            if (!presentes.Contains(valor))
            {
                inexistentes[indice++] = valor;
            }
        }

        return new ConjuntoDePrueba(datos, existentes, inexistentes);
    }
}
