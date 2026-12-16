using System.Globalization;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Arreglos;

/// <summary>
/// Búsqueda binaria (dicotómica): compara la clave con el elemento central del rango y
/// descarta la mitad donde no puede estar. Cada iteración reduce el rango a la mitad.
/// <para>
/// Tiempo: mejor O(1) (la clave está justo en el centro); promedio y peor O(log n), con
/// a lo más ⌊log2 n⌋ + 1 iteraciones.
/// </para>
/// <para>
/// Espacio adicional: O(1) (versión iterativa). Prerrequisito: datos ordenados y acceso
/// directo por posición.
/// </para>
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class BusquedaBinaria<T> where T : IComparable<T>
{
    private const string PlantillaDeIteracion =
        "rango [{0}..{1}], centro {2} = {3}: {4}";

    /// <summary>Nombre para menús y reportes.</summary>
    public string Nombre => "Binaria";

    /// <summary>Busca la clave en datos ordenados. O(log n).</summary>
    /// <param name="datos">Elementos en orden ascendente.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <returns>Una posición donde está la clave, con comparaciones e iteraciones.</returns>
    /// <exception cref="ArgumentNullException">Si los datos son nulos.</exception>
    public ResultadoDeBusqueda Buscar(ArregloOrdenado<T> datos, T clave) => BuscarConObservador(datos, clave, observador: null);

    /// <summary>Busca la clave e informa cada división del rango. O(log n).</summary>
    /// <param name="datos">Elementos en orden ascendente.</param>
    /// <param name="clave">Valor buscado.</param>
    /// <param name="observador">Recibe la descripción de cada iteración.</param>
    /// <returns>Una posición donde está la clave, con comparaciones e iteraciones.</returns>
    public ResultadoDeBusqueda Buscar(ArregloOrdenado<T> datos, T clave, IObservadorDeBusqueda observador)
    {
        Validar.NoNulo(observador);
        return BuscarConObservador(datos, clave, observador);
    }

    /// <summary>
    /// Versión clásica de los libros de texto, con dos comparaciones por iteración: primero
    /// "¿es igual?" y, si no, "¿es menor?". Por eso, en una búsqueda exitosa,
    /// comparaciones = 2 · iteraciones - 1, y en una fallida, comparaciones = 2 · iteraciones. O(log n): a lo más ⌊log2 n⌋ + 1 iteraciones.
    /// </summary>
    private static ResultadoDeBusqueda BuscarConObservador(ArregloOrdenado<T> datos, T clave, IObservadorDeBusqueda? observador)
    {
        Validar.NoNulo(datos);
        int inicio = 0;
        int fin = datos.Longitud - 1;
        long comparaciones = 0;
        int iteraciones = 0;

        // Invariante: si la clave está en el arreglo, está dentro de [inicio..fin].
        while (inicio <= fin)
        {
            iteraciones++;
            // Se calcula así y no como (inicio + fin) / 2 para que la suma no desborde int.
            int centro = inicio + ((fin - inicio) / 2);
            T valor = datos[centro];

            comparaciones++;
            if (valor.CompareTo(clave) == 0)
            {
                Informar(observador, iteraciones, inicio, fin, centro, valor, "es la clave buscada");
                return ResultadoDeBusqueda.EncontradoEn(centro, comparaciones, iteraciones);
            }

            comparaciones++;
            if (valor.CompareTo(clave) < 0)
            {
                Informar(observador, iteraciones, inicio, fin, centro, valor, "es menor; se descarta la mitad izquierda");
                // La clave es mayor que el centro: solo puede estar a su derecha.
                inicio = centro + 1;
            }
            else
            {
                Informar(observador, iteraciones, inicio, fin, centro, valor, "es mayor; se descarta la mitad derecha");
                // La clave es menor que el centro: solo puede estar a su izquierda.
                fin = centro - 1;
            }
        }

        // El rango quedó vacío (inicio > fin): la clave no está.
        return ResultadoDeBusqueda.NoEncontrado(comparaciones, iteraciones);
    }

    /// <summary>Describe una iteración al observador, si lo hay; sin observador no se arma ningún texto. O(1).</summary>
    /// <param name="observador">Destino de la descripción, o <c>null</c>.</param>
    /// <param name="iteracion">Número de iteración, desde 1.</param>
    /// <param name="inicio">Inicio del rango vigente.</param>
    /// <param name="fin">Fin del rango vigente.</param>
    /// <param name="centro">Posición comparada.</param>
    /// <param name="valor">Valor en el centro.</param>
    /// <param name="decision">Qué mitad se descarta.</param>
    private static void Informar(IObservadorDeBusqueda? observador, int iteracion, int inicio, int fin, int centro, T valor, string decision)
    {
        observador?.AlIterar(iteracion, string.Format(CultureInfo.CurrentCulture, PlantillaDeIteracion, inicio, fin, centro, valor, decision));
    }
}
