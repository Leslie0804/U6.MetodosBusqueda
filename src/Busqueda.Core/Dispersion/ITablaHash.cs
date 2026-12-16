using Busqueda.Core.Comun;

namespace Busqueda.Core.Dispersion;

/// <summary>
/// Tabla de dispersión (hash) que asocia claves únicas con valores. Ubica cada clave en una
/// cubeta calculada por una función de dispersión, así que en promedio inserta, busca y
/// elimina en O(1), siempre que el factor de carga se mantenga acotado.
/// </summary>
/// <typeparam name="TClave">Tipo de las claves.</typeparam>
/// <typeparam name="TValor">Tipo de los valores.</typeparam>
public interface ITablaHash<TClave, TValor> where TClave : notnull
{
    /// <summary>Nombre del método de resolución de colisiones.</summary>
    string Nombre { get; }

    /// <summary>Número de claves guardadas.</summary>
    int Cantidad { get; }

    /// <summary>Número de cubetas o casillas.</summary>
    int Capacidad { get; }

    /// <summary>Factor de carga α = Cantidad / Capacidad.</summary>
    double FactorDeCarga { get; }

    /// <summary>Función de dispersión en uso.</summary>
    IFuncionDeDispersion<TClave> Dispersion { get; }

    /// <summary>Agrega una clave nueva con su valor.</summary>
    /// <param name="clave">Clave que no debe existir en la tabla.</param>
    /// <param name="valor">Valor asociado.</param>
    /// <exception cref="InvalidOperationException">Si la clave ya existe.</exception>
    void Insertar(TClave clave, TValor valor);

    /// <summary>Busca una clave y cuenta el trabajo realizado.</summary>
    /// <param name="clave">Clave buscada.</param>
    /// <returns>Si se encontró, en qué cubeta, y cuántas comparaciones e iteraciones hubo.</returns>
    ResultadoDeBusqueda Buscar(TClave clave);

    /// <summary>Busca una clave e informa cada nodo o casilla revisada.</summary>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="observador">Recibe la descripción de cada iteración.</param>
    /// <returns>Si se encontró, en qué cubeta, y cuántas comparaciones e iteraciones hubo.</returns>
    ResultadoDeBusqueda Buscar(TClave clave, IObservadorDeBusqueda observador);

    /// <summary>Obtiene el valor asociado a una clave, si existe.</summary>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="valor">Valor asociado, o el valor predeterminado si no existe.</param>
    /// <returns><c>true</c> si la clave existe.</returns>
    bool IntentarObtener(TClave clave, out TValor valor);

    /// <summary>Elimina una clave.</summary>
    /// <param name="clave">Clave que se elimina.</param>
    /// <returns><c>true</c> si existía y se eliminó.</returns>
    bool Eliminar(TClave clave);

    /// <summary>Calcula cubetas ocupadas, colisiones y la cadena o el sondeo más largo. O(m + n).</summary>
    /// <returns>Las estadísticas actuales.</returns>
    EstadisticasDeTabla CalcularEstadisticas();

    /// <summary>Describe el contenido de cada cubeta, para dibujar la tabla. O(m + n).</summary>
    /// <returns>Un renglón por cubeta.</returns>
    IReadOnlyList<DescripcionDeCubeta> DescribirCubetas();
}
