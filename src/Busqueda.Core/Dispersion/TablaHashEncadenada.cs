using System.Globalization;
using System.Text;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Dispersion;

/// <summary>
/// Tabla hash con <b>encadenamiento separado</b>: cada cubeta guarda una lista enlazada con todas
/// las claves que la función de dispersión mandó ahí. Una colisión solo alarga la cadena.
/// <para>
/// Tiempo promedio con factor de carga α = n/m: búsqueda exitosa 1 + α/2 nodos revisados;
/// fallida α nodos; inserción O(1) más la verificación de duplicados. Peor caso O(n), si todas
/// las claves caen en la misma cubeta.
/// </para>
/// <para>Espacio: O(m + n); α puede ser mayor que 1.</para>
/// </summary>
/// <typeparam name="TClave">Tipo de las claves.</typeparam>
/// <typeparam name="TValor">Tipo de los valores.</typeparam>
public sealed class TablaHashEncadenada<TClave, TValor> : ITablaHash<TClave, TValor> where TClave : notnull
{
    /// <summary>Capacidad inicial si no se indica otra (un número primo).</summary>
    public const int CapacidadPredeterminada = 11;

    /// <summary>Factor de carga que, al superarse, provoca el crecimiento de la tabla.</summary>
    public const double FactorDeCargaMaximoPredeterminado = 1.0;

    private const int CapacidadMinima = 1;
    private const string Fin = "null";

    private readonly double _factorDeCargaMaximo;
    private readonly EqualityComparer<TClave> _comparador = EqualityComparer<TClave>.Default;
    private Nodo?[] _cubetas;

    /// <summary>Crea una tabla vacía. O(m) para crear las cubetas.</summary>
    /// <param name="capacidadInicial">Número de cubetas inicial (se recomienda un primo).</param>
    /// <param name="dispersion">Función de dispersión; por omisión, el método de la división.</param>
    /// <param name="factorDeCargaMaximo">α máximo antes de crecer; debe ser mayor que 0.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si la capacidad o el factor no son válidos.</exception>
    public TablaHashEncadenada(
        int capacidadInicial = CapacidadPredeterminada,
        IFuncionDeDispersion<TClave>? dispersion = null,
        double factorDeCargaMaximo = FactorDeCargaMaximoPredeterminado)
    {
        Validar.MayorOIgualA(capacidadInicial, CapacidadMinima);
        if (!(factorDeCargaMaximo > 0) || double.IsInfinity(factorDeCargaMaximo))
        {
            throw new ArgumentOutOfRangeException(nameof(factorDeCargaMaximo), factorDeCargaMaximo, "El factor de carga máximo debe ser un número positivo.");
        }

        _cubetas = new Nodo?[capacidadInicial];
        Dispersion = dispersion ?? new DispersionPorDivision<TClave>();
        _factorDeCargaMaximo = factorDeCargaMaximo;
    }

    /// <inheritdoc />
    public string Nombre => "Encadenamiento";

    /// <inheritdoc />
    public int Cantidad { get; private set; }

    /// <inheritdoc />
    public int Capacidad => _cubetas.Length;

    /// <inheritdoc />
    public double FactorDeCarga => (double)Cantidad / Capacidad;

    /// <inheritdoc />
    public IFuncionDeDispersion<TClave> Dispersion { get; }

    /// <summary>Inserta al inicio de la cadena de su cubeta. O(1 + α) promedio.</summary>
    /// <param name="clave">Clave nueva.</param>
    /// <param name="valor">Valor asociado.</param>
    public void Insertar(TClave clave, TValor valor)
    {
        Validar.NoNulo(clave);
        int cubeta = Dispersion.Calcular(clave, Capacidad);
        if (BuscarNodo(_cubetas[cubeta], clave) is not null)
        {
            throw new InvalidOperationException($"La clave {clave} ya existe en la tabla.");
        }

        // Se inserta al inicio porque no hay que recorrer la cadena para llegar al final: O(1).
        _cubetas[cubeta] = new Nodo(clave, valor, _cubetas[cubeta]);
        Cantidad++;

        if (FactorDeCarga > _factorDeCargaMaximo)
        {
            Redimensionar();
        }
    }

    /// <inheritdoc />
    public ResultadoDeBusqueda Buscar(TClave clave) => BuscarConObservador(clave, observador: null);

    /// <inheritdoc />
    public ResultadoDeBusqueda Buscar(TClave clave, IObservadorDeBusqueda observador)
    {
        Validar.NoNulo(observador);
        return BuscarConObservador(clave, observador);
    }

    /// <inheritdoc />
    public bool IntentarObtener(TClave clave, out TValor valor)
    {
        Validar.NoNulo(clave);
        Nodo? nodo = BuscarNodo(_cubetas[Dispersion.Calcular(clave, Capacidad)], clave);
        valor = nodo is null ? default! : nodo.Valor;
        return nodo is not null;
    }

    /// <summary>Quita el nodo de su cadena enlazando su anterior con su siguiente. O(1 + α) promedio.</summary>
    /// <param name="clave">Clave que se elimina.</param>
    /// <returns><c>true</c> si existía.</returns>
    public bool Eliminar(TClave clave)
    {
        Validar.NoNulo(clave);
        int cubeta = Dispersion.Calcular(clave, Capacidad);
        Nodo? anterior = null;
        for (Nodo? actual = _cubetas[cubeta]; actual is not null; anterior = actual, actual = actual.Siguiente)
        {
            if (!_comparador.Equals(actual.Clave, clave))
            {
                continue;
            }

            // Si es el primero, la cubeta apunta ahora al segundo; si no, el anterior se salta al actual.
            if (anterior is null)
            {
                _cubetas[cubeta] = actual.Siguiente;
            }
            else
            {
                anterior.Siguiente = actual.Siguiente;
            }

            Cantidad--;
            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public EstadisticasDeTabla CalcularEstadisticas()
    {
        int ocupadas = 0;
        int cadenaMaxima = 0;
        foreach (Nodo? primero in _cubetas)
        {
            int longitud = ContarNodos(primero);
            if (longitud > 0)
            {
                ocupadas++;
            }

            cadenaMaxima = Math.Max(cadenaMaxima, longitud);
        }

        // Cada cubeta ocupada aloja sin conflicto a su primera clave; las demás chocaron con ella.
        return new EstadisticasDeTabla(Cantidad, Capacidad, ocupadas, Cantidad - ocupadas, cadenaMaxima);
    }

    /// <inheritdoc />
    public IReadOnlyList<DescripcionDeCubeta> DescribirCubetas()
    {
        var descripciones = new DescripcionDeCubeta[Capacidad];
        for (int cubeta = 0; cubeta < Capacidad; cubeta++)
        {
            descripciones[cubeta] = new DescripcionDeCubeta(cubeta, DescribirCadena(_cubetas[cubeta]));
        }

        return descripciones;
    }

    /// <summary>Calcula h(k) y recorre solo la cadena de esa cubeta. O(1 + α) promedio; O(n) si todas las claves caen en la misma cubeta.</summary>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="observador">Recibe cada nodo revisado, o <c>null</c>.</param>
    /// <returns>Cubeta donde está la clave; iteraciones = nodos revisados.</returns>
    private ResultadoDeBusqueda BuscarConObservador(TClave clave, IObservadorDeBusqueda? observador)
    {
        Validar.NoNulo(clave);
        int cubeta = Dispersion.Calcular(clave, Capacidad);
        int nodosRevisados = 0;

        // Solo se recorre la cadena de UNA cubeta; por eso el costo depende de α y no de n.
        for (Nodo? nodo = _cubetas[cubeta]; nodo is not null; nodo = nodo.Siguiente)
        {
            nodosRevisados++;
            bool esIgual = _comparador.Equals(nodo.Clave, clave);
            observador?.AlIterar(nodosRevisados, string.Format(
                CultureInfo.CurrentCulture, "cubeta {0}, nodo {1}: {2} {3} {4}",
                cubeta, nodosRevisados, nodo.Clave, esIgual ? "es igual a" : "no es igual a", clave));

            if (esIgual)
            {
                // En encadenamiento cada nodo revisado cuesta exactamente una comparación.
                return ResultadoDeBusqueda.EncontradoEn(cubeta, nodosRevisados, nodosRevisados);
            }
        }

        return ResultadoDeBusqueda.NoEncontrado(nodosRevisados, nodosRevisados);
    }

    /// <summary>Recorre una cadena hasta hallar el nodo con la clave. O(longitud de la cadena).</summary>
    /// <param name="primero">Primer nodo de la cadena.</param>
    /// <param name="clave">Clave buscada.</param>
    /// <returns>El nodo o <c>null</c> si no está.</returns>
    private Nodo? BuscarNodo(Nodo? primero, TClave clave)
    {
        for (Nodo? nodo = primero; nodo is not null; nodo = nodo.Siguiente)
        {
            if (_comparador.Equals(nodo.Clave, clave))
            {
                return nodo;
            }
        }

        return null;
    }

    /// <summary>
    /// Duplica la tabla (al siguiente primo de 2m + 1) y reubica cada nodo, porque su cubeta
    /// depende de m y cambia al cambiar m. O(m + n), pero ocurre pocas veces: amortizado O(1).
    /// </summary>
    private void Redimensionar()
    {
        Nodo?[] anteriores = _cubetas;
        _cubetas = new Nodo?[NumerosPrimos.SiguientePrimo((2 * anteriores.Length) + 1)];
        foreach (Nodo? primero in anteriores)
        {
            Nodo? nodo = primero;
            while (nodo is not null)
            {
                Nodo? siguiente = nodo.Siguiente;
                int cubeta = Dispersion.Calcular(nodo.Clave, Capacidad);
                // Se reutiliza el mismo nodo: solo se cambia a qué cadena pertenece.
                nodo.Siguiente = _cubetas[cubeta];
                _cubetas[cubeta] = nodo;
                nodo = siguiente;
            }
        }
    }

    /// <summary>Cuenta los nodos de una cadena. O(longitud de la cadena).</summary>
    /// <param name="primero">Primer nodo de la cadena.</param>
    /// <returns>Número de nodos.</returns>
    private static int ContarNodos(Nodo? primero)
    {
        int longitud = 0;
        for (Nodo? nodo = primero; nodo is not null; nodo = nodo.Siguiente)
        {
            longitud++;
        }

        return longitud;
    }

    /// <summary>Escribe una cadena como "36 -> 25 -> 14 -> null". O(longitud de la cadena).</summary>
    /// <param name="primero">Primer nodo de la cadena.</param>
    /// <returns>Texto de la cadena o "(vacía)".</returns>
    private static string DescribirCadena(Nodo? primero)
    {
        if (primero is null)
        {
            return "(vacía)";
        }

        var texto = new StringBuilder();
        for (Nodo? nodo = primero; nodo is not null; nodo = nodo.Siguiente)
        {
            texto.Append(CultureInfo.CurrentCulture, $"{nodo.Clave} -> ");
        }

        return texto.Append(Fin).ToString();
    }

    /// <summary>Nodo de la lista enlazada de una cubeta.</summary>
    private sealed class Nodo(TClave clave, TValor valor, Nodo? siguiente)
    {
        public TClave Clave { get; } = clave;

        public TValor Valor { get; } = valor;

        public Nodo? Siguiente { get; set; } = siguiente;
    }
}
