using Busqueda.Core.Dispersion;

namespace Busqueda.Tests.Soporte;

/// <summary>
/// Fuente de datos para las teorías de tablas hash: el tipo de tabla se pasa por nombre (un
/// texto se ve en el Explorador de pruebas) y se crea de nuevo en cada caso.
/// </summary>
public static class Tablas
{
    /// <summary>Nombre del caso de teoría para la tabla con encadenamiento.</summary>
    public const string Encadenamiento = "Encadenamiento";
    /// <summary>Nombre del caso de teoría para la tabla con sondeo lineal.</summary>
    public const string SondeoLineal = "Sondeo lineal";

    /// <summary>Los dos tipos de tabla, como datos de teoría. O(1).</summary>
    /// <returns>Un caso por tipo.</returns>
    public static TheoryData<string> Tipos()
    {
        var datos = new TheoryData<string>();
        datos.Add(Encadenamiento);
        datos.Add(SondeoLineal);
        return datos;
    }

    /// <summary>Crea una tabla vacía del tipo indicado. O(m).</summary>
    /// <param name="tipo">Nombre del tipo.</param>
    /// <param name="capacidad">Capacidad inicial.</param>
    /// <returns>La tabla.</returns>
    public static ITablaHash<int, int> Crear(string tipo, int capacidad = 11) => tipo == Encadenamiento
        ? new TablaHashEncadenada<int, int>(capacidad)
        : new TablaHashSondeoLineal<int, int>(capacidad);

    /// <summary>Enteros distintos reproducibles, con negativos.</summary>
    public static int[] ClavesDistintas(int cantidad, int semilla = 11)
    {
        var aleatorio = new Random(semilla);
        var vistas = new HashSet<int>();
        int[] claves = new int[cantidad];
        for (int indice = 0; indice < cantidad;)
        {
            int valor = aleatorio.Next(-1_000_000, 1_000_000);
            if (vistas.Add(valor))
            {
                claves[indice++] = valor;
            }
        }

        return claves;
    }
}
