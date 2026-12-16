using Busqueda.Core.Comun;

namespace Busqueda.Core.Arreglos;

/// <summary>
/// Arreglo que garantiza estar ordenado de menor a mayor. La búsqueda binaria y la secuencial
/// con corte lo exigen como parámetro, de modo que su prerrequisito (orden previo) queda
/// asegurado por el tipo de dato y no puede olvidarse. Guarda una copia propia para que nadie
/// pueda desordenarlo desde fuera.
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class ArregloOrdenado<T> where T : IComparable<T>
{
    private readonly T[] _datos;

    /// <summary>Constructor privado: solo las fábricas, que garantizan el orden, pueden crear instancias. O(1).</summary>
    /// <param name="datos">Arreglo ya ordenado y propio de la instancia.</param>
    private ArregloOrdenado(T[] datos)
    {
        _datos = datos;
    }

    /// <summary>Número de elementos.</summary>
    public int Longitud => _datos.Length;

    /// <summary>Elemento en la posición indicada. O(1).</summary>
    /// <param name="indice">Posición entre 0 y Longitud - 1.</param>
    public T this[int indice] => _datos[indice];

    /// <summary>
    /// Copia y ordena los datos. Es el costo de preparación de la búsqueda binaria:
    /// O(n log n), que se paga una sola vez.
    /// </summary>
    /// <param name="datos">Datos en cualquier orden; no se modifican.</param>
    /// <returns>Un arreglo ordenado nuevo.</returns>
    /// <exception cref="ArgumentNullException">Si los datos son nulos.</exception>
    public static ArregloOrdenado<T> OrdenarCopia(IEnumerable<T> datos)
    {
        Validar.NoNulo(datos);
        T[] copia = [.. datos];
        Array.Sort(copia);
        return new ArregloOrdenado<T>(copia);
    }

    /// <summary>
    /// Copia datos que deberían venir ordenados y verifica que así sea. O(n).
    /// </summary>
    /// <param name="datos">Datos en orden ascendente (se permiten repetidos).</param>
    /// <returns>Un arreglo ordenado nuevo.</returns>
    /// <exception cref="ArgumentNullException">Si los datos son nulos.</exception>
    /// <exception cref="InvalidOperationException">Si los datos no están ordenados.</exception>
    public static ArregloOrdenado<T> DesdeDatosOrdenados(IEnumerable<T> datos)
    {
        Validar.NoNulo(datos);
        T[] copia = [.. datos];
        for (int indice = 1; indice < copia.Length; indice++)
        {
            if (copia[indice - 1].CompareTo(copia[indice]) > 0)
            {
                throw new InvalidOperationException(
                    $"Los datos no están ordenados: en la posición {indice} aparece {copia[indice]} después de {copia[indice - 1]}.");
            }
        }

        return new ArregloOrdenado<T>(copia);
    }

    /// <summary>Copia de los elementos, para mostrarlos. O(n).</summary>
    /// <returns>Un arreglo nuevo con los elementos en orden.</returns>
    public T[] ACopia() => (T[])_datos.Clone();
}
