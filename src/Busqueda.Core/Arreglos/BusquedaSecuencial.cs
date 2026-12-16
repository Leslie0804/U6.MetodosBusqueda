using System.Globalization;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Arreglos;

/// <summary>
/// Búsqueda secuencial (lineal): revisa los elementos uno por uno desde el inicio hasta
/// encontrar la clave o llegar al final. No necesita orden previo.
/// <para>
/// Tiempo: mejor O(1) (la clave está en la primera posición); promedio O(n), con (n+1)/2
/// comparaciones si la clave existe y es igualmente probable en cualquier posición; peor O(n),
/// con n comparaciones si la clave no está o está al final.
/// </para>
/// <para>Espacio adicional: O(1).</para>
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class BusquedaSecuencial<T>
{
    private const string PlantillaDeIteracion = "posición {0}: {1} {2} {3}";

    /// <summary>Nombre para menús y reportes.</summary>
    public string Nombre => "Secuencial";

    /// <summary>Busca la primera aparición de la clave. O(n).</summary>
    /// <param name="datos">Elementos en cualquier orden.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <returns>La posición de la primera aparición, con comparaciones e iteraciones.</returns>
    /// <exception cref="ArgumentNullException">Si los datos son nulos.</exception>
    public ResultadoDeBusqueda Buscar(T[] datos, T clave) => BuscarConObservador(datos, clave, observador: null);

    /// <summary>Busca la clave e informa cada posición revisada. O(n).</summary>
    /// <param name="datos">Elementos en cualquier orden.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <param name="observador">Recibe la descripción de cada iteración.</param>
    /// <returns>La posición de la primera aparición, con comparaciones e iteraciones.</returns>
    public ResultadoDeBusqueda Buscar(T[] datos, T clave, IObservadorDeBusqueda observador)
    {
        Validar.NoNulo(observador);
        return BuscarConObservador(datos, clave, observador);
    }

    /// <summary>Recorre desde la posición 0 hasta encontrar la clave o terminar el arreglo. O(n): (n + 1)/2 comparaciones en promedio si existe y n si no existe.</summary>
    /// <param name="datos">Elementos en cualquier orden.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <param name="observador">Recibe cada iteración, o <c>null</c>.</param>
    /// <returns>Primera posición donde está la clave, con comparaciones e iteraciones.</returns>
    private static ResultadoDeBusqueda BuscarConObservador(T[] datos, T clave, IObservadorDeBusqueda? observador)
    {
        Validar.NoNulo(datos);
        EqualityComparer<T> comparador = EqualityComparer<T>.Default;

        for (int posicion = 0; posicion < datos.Length; posicion++)
        {
            bool esIgual = comparador.Equals(datos[posicion], clave);
            Informar(observador, posicion, datos[posicion], clave, esIgual);

            // Cada vuelta hace exactamente una comparación, así que ambas cuentas valen posicion + 1.
            if (esIgual)
            {
                return ResultadoDeBusqueda.EncontradoEn(posicion, posicion + 1, posicion + 1);
            }
        }

        return ResultadoDeBusqueda.NoEncontrado(datos.Length, datos.Length);
    }

    /// <summary>Describe la comparación de una posición al observador, si lo hay. O(1).</summary>
    /// <param name="observador">Destino de la descripción, o <c>null</c>.</param>
    /// <param name="posicion">Posición revisada.</param>
    /// <param name="valor">Valor en esa posición.</param>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="esIgual">Resultado de la comparación.</param>
    private static void Informar(IObservadorDeBusqueda? observador, int posicion, T valor, T clave, bool esIgual)
    {
        if (observador is null)
        {
            return;
        }

        string resultado = esIgual ? "es igual a" : "no es igual a";
        observador.AlIterar(posicion + 1, string.Format(CultureInfo.CurrentCulture, PlantillaDeIteracion, posicion, valor, resultado, clave));
    }
}
