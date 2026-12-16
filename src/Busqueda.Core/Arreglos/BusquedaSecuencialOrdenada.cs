using System.Globalization;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Arreglos;

/// <summary>
/// Búsqueda secuencial con corte sobre datos ordenados: recorre de izquierda a derecha, pero
/// se detiene en cuanto encuentra un elemento mayor que la clave, porque a partir de ahí ya no
/// puede aparecer.
/// <para>
/// Tiempo: O(n) en el peor caso, igual que la secuencial simple; la ventaja está en las
/// búsquedas fallidas, que en promedio revisan cerca de n/2 posiciones en lugar de n.
/// </para>
/// <para>Espacio adicional: O(1). Prerrequisito: datos ordenados.</para>
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class BusquedaSecuencialOrdenada<T> where T : IComparable<T>
{
    private const string PlantillaDeIteracion = "posición {0}: {1} {2} {3}{4}";

    /// <summary>Nombre para menús y reportes.</summary>
    public string Nombre => "Secuencial con corte";

    /// <summary>Busca la clave en datos ordenados. O(n).</summary>
    /// <param name="datos">Elementos en orden ascendente.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <returns>La posición de la primera aparición, con comparaciones e iteraciones.</returns>
    /// <exception cref="ArgumentNullException">Si los datos son nulos.</exception>
    public ResultadoDeBusqueda Buscar(ArregloOrdenado<T> datos, T clave) => BuscarConObservador(datos, clave, observador: null);

    /// <summary>Busca la clave e informa cada posición revisada. O(n).</summary>
    /// <param name="datos">Elementos en orden ascendente.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <param name="observador">Recibe la descripción de cada iteración.</param>
    /// <returns>La posición de la primera aparición, con comparaciones e iteraciones.</returns>
    public ResultadoDeBusqueda Buscar(ArregloOrdenado<T> datos, T clave, IObservadorDeBusqueda observador)
    {
        Validar.NoNulo(observador);
        return BuscarConObservador(datos, clave, observador);
    }

    /// <summary>Recorre en orden y se detiene en cuanto aparece un elemento mayor que la clave. O(n): cerca de n/2 comparaciones tanto si existe como si no.</summary>
    /// <param name="datos">Elementos en orden ascendente.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <param name="observador">Recibe cada iteración, o <c>null</c>.</param>
    /// <returns>Posición de la clave, con comparaciones e iteraciones.</returns>
    private static ResultadoDeBusqueda BuscarConObservador(ArregloOrdenado<T> datos, T clave, IObservadorDeBusqueda? observador)
    {
        Validar.NoNulo(datos);
        long comparaciones = 0;

        for (int posicion = 0; posicion < datos.Longitud; posicion++)
        {
            // Una sola comparación de tres vías decide los tres casos: igual, menor o mayor.
            int orden = datos[posicion].CompareTo(clave);
            comparaciones++;
            Informar(observador, posicion, datos[posicion], clave, orden);

            if (orden == 0)
            {
                return ResultadoDeBusqueda.EncontradoEn(posicion, comparaciones, posicion + 1);
            }

            // El elemento actual ya es mayor que la clave: como los siguientes son todavía
            // mayores, la clave no puede estar más adelante y se corta la búsqueda.
            if (orden > 0)
            {
                return ResultadoDeBusqueda.NoEncontrado(comparaciones, posicion + 1);
            }
        }

        return ResultadoDeBusqueda.NoEncontrado(comparaciones, datos.Longitud);
    }

    /// <summary>Describe la comparación de tres vías de una posición al observador, si lo hay. O(1).</summary>
    /// <param name="observador">Destino de la descripción, o <c>null</c>.</param>
    /// <param name="posicion">Posición revisada.</param>
    /// <param name="valor">Valor en esa posición.</param>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="orden">Resultado de CompareTo: negativo, cero o positivo.</param>
    private static void Informar(IObservadorDeBusqueda? observador, int posicion, T valor, T clave, int orden)
    {
        if (observador is null)
        {
            return;
        }

        string relacion = orden switch
        {
            0 => "es igual a",
            > 0 => "es mayor que",
            _ => "es menor que",
        };
        string consecuencia = orden > 0 ? "; se corta la búsqueda" : string.Empty;
        observador.AlIterar(posicion + 1, string.Format(CultureInfo.CurrentCulture, PlantillaDeIteracion, posicion, valor, relacion, clave, consecuencia));
    }
}
