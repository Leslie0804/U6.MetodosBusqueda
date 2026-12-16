using System.Globalization;
using Busqueda.Core.Comun;

namespace Busqueda.Core.Dispersion;

/// <summary>
/// Tabla hash con <b>direccionamiento abierto y sondeo lineal</b>: todas las claves viven en el
/// mismo arreglo. Si la casilla h(k) está ocupada, se prueba h(k)+1, h(k)+2… (de forma
/// circular) hasta hallar una libre. Al eliminar se deja una marca de "borrada" para no cortar
/// las secuencias de sondeo de otras claves.
/// <para>
/// Tiempo promedio con α = n/m (Knuth): búsqueda exitosa ½(1 + 1/(1−α)) casillas sondeadas;
/// fallida ½(1 + 1/(1−α)²). Crece muy rápido cuando α se acerca a 1, por el agrupamiento
/// primario (las claves forman bloques contiguos que siguen creciendo). Peor caso O(n).
/// </para>
/// <para>Espacio: O(m), sin memoria extra por nodo; α siempre debe ser menor que 1.</para>
/// </summary>
/// <typeparam name="TClave">Tipo de las claves.</typeparam>
/// <typeparam name="TValor">Tipo de los valores.</typeparam>
public sealed class TablaHashSondeoLineal<TClave, TValor> : ITablaHash<TClave, TValor> where TClave : notnull
{
    /// <summary>Capacidad inicial si no se indica otra (un número primo).</summary>
    public const int CapacidadPredeterminada = 11;

    /// <summary>Factor de carga máximo recomendado para sondeo lineal.</summary>
    public const double FactorDeCargaMaximoPredeterminado = 0.75;

    private const int CapacidadMinima = 1;
    private const int SinCasillaBorrada = -1;

    private readonly double _factorDeCargaMaximo;
    private readonly EqualityComparer<TClave> _comparador = EqualityComparer<TClave>.Default;
    private Casilla[] _casillas;
    private int _borradas;

    /// <summary>Crea una tabla vacía. O(m) para crear las casillas.</summary>
    /// <param name="capacidadInicial">Número de casillas inicial (se recomienda un primo).</param>
    /// <param name="dispersion">Función de dispersión; por omisión, el método de la división.</param>
    /// <param name="factorDeCargaMaximo">α máximo antes de crecer; debe estar entre 0 y 1 (sin incluirlos).</param>
    /// <exception cref="ArgumentOutOfRangeException">Si la capacidad o el factor no son válidos.</exception>
    public TablaHashSondeoLineal(
        int capacidadInicial = CapacidadPredeterminada,
        IFuncionDeDispersion<TClave>? dispersion = null,
        double factorDeCargaMaximo = FactorDeCargaMaximoPredeterminado)
    {
        Validar.MayorOIgualA(capacidadInicial, CapacidadMinima);
        if (!(factorDeCargaMaximo > 0 && factorDeCargaMaximo < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(factorDeCargaMaximo), factorDeCargaMaximo, "En direccionamiento abierto el factor de carga máximo debe estar entre 0 y 1.");
        }

        _casillas = new Casilla[capacidadInicial];
        Dispersion = dispersion ?? new DispersionPorDivision<TClave>();
        _factorDeCargaMaximo = factorDeCargaMaximo;
    }

    /// <summary>Estado de una casilla. Borrada no es lo mismo que vacía: la búsqueda se detiene en una vacía, pero sigue de largo en una borrada.</summary>
    private enum EstadoDeCasilla : byte
    {
        Vacia,
        Ocupada,
        Borrada,
    }

    /// <inheritdoc />
    public string Nombre => "Sondeo lineal";

    /// <inheritdoc />
    public int Cantidad { get; private set; }

    /// <inheritdoc />
    public int Capacidad => _casillas.Length;

    /// <inheritdoc />
    public double FactorDeCarga => (double)Cantidad / Capacidad;

    /// <inheritdoc />
    public IFuncionDeDispersion<TClave> Dispersion { get; }

    /// <summary>Coloca la clave en la primera casilla libre a partir de h(k). O(1/(1−α)²) promedio.</summary>
    /// <param name="clave">Clave nueva.</param>
    /// <param name="valor">Valor asociado.</param>
    public void Insertar(TClave clave, TValor valor)
    {
        Validar.NoNulo(clave);
        // Las casillas borradas también alargan los sondeos, así que cuentan para decidir si crecer.
        if (Cantidad + _borradas + 1 > _factorDeCargaMaximo * Capacidad)
        {
            Redimensionar();
        }

        int destino = BuscarCasillaParaInsertar(clave);
        if (_casillas[destino].Estado == EstadoDeCasilla.Borrada)
        {
            _borradas--;
        }

        _casillas[destino] = new Casilla(clave, valor, EstadoDeCasilla.Ocupada);
        Cantidad++;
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
        ResultadoDeBusqueda resultado = BuscarConObservador(clave, observador: null);
        valor = resultado.Encontrado ? _casillas[resultado.Posicion].Valor : default!;
        return resultado.Encontrado;
    }

    /// <summary>Marca la casilla como borrada (no como vacía). O(1/(1−α)²) promedio.</summary>
    /// <param name="clave">Clave que se elimina.</param>
    /// <returns><c>true</c> si existía.</returns>
    public bool Eliminar(TClave clave)
    {
        ResultadoDeBusqueda resultado = BuscarConObservador(clave, observador: null);
        if (!resultado.Encontrado)
        {
            return false;
        }

        // Si se dejara vacía, una búsqueda posterior de otra clave que pasó por aquí al
        // insertarse se detendría antes de tiempo y la daría por inexistente.
        _casillas[resultado.Posicion] = new Casilla(default!, default!, EstadoDeCasilla.Borrada);
        Cantidad--;
        _borradas++;
        return true;
    }

    /// <inheritdoc />
    public EstadisticasDeTabla CalcularEstadisticas()
    {
        int desplazadas = 0;
        int sondeoMaximo = 0;
        for (int posicion = 0; posicion < Capacidad; posicion++)
        {
            Casilla casilla = _casillas[posicion];
            if (casilla.Estado != EstadoDeCasilla.Ocupada)
            {
                continue;
            }

            int sondeos = DistanciaCircular(Dispersion.Calcular(casilla.Clave, Capacidad), posicion) + 1;
            sondeoMaximo = Math.Max(sondeoMaximo, sondeos);
            if (sondeos > 1)
            {
                desplazadas++;
            }
        }

        return new EstadisticasDeTabla(Cantidad, Capacidad, Cantidad, desplazadas, sondeoMaximo);
    }

    /// <inheritdoc />
    public IReadOnlyList<DescripcionDeCubeta> DescribirCubetas()
    {
        var descripciones = new DescripcionDeCubeta[Capacidad];
        for (int posicion = 0; posicion < Capacidad; posicion++)
        {
            descripciones[posicion] = new DescripcionDeCubeta(posicion, DescribirCasilla(_casillas[posicion]));
        }

        return descripciones;
    }

    /// <summary>Sondea h(k), h(k)+1, … hasta hallar la clave o una casilla vacía; las borradas se saltan. O(1/(1−α)²) promedio en una búsqueda fallida; O(m) en el peor caso.</summary>
    /// <param name="clave">Clave buscada.</param>
    /// <param name="observador">Recibe cada casilla sondeada, o <c>null</c>.</param>
    /// <returns>Casilla donde está la clave; iteraciones = casillas sondeadas.</returns>
    private ResultadoDeBusqueda BuscarConObservador(TClave clave, IObservadorDeBusqueda? observador)
    {
        Validar.NoNulo(clave);
        int inicio = Dispersion.Calcular(clave, Capacidad);
        long comparaciones = 0;

        for (int sondeo = 0; sondeo < Capacidad; sondeo++)
        {
            // El módulo hace el recorrido circular: después de la última casilla sigue la 0.
            int posicion = (inicio + sondeo) % Capacidad;
            Casilla casilla = _casillas[posicion];
            int iteracion = sondeo + 1;

            if (casilla.Estado == EstadoDeCasilla.Vacia)
            {
                // Una casilla que nunca se usó corta la secuencia: si la clave existiera, se
                // habría colocado aquí o antes.
                Informar(observador, iteracion, posicion, "vacía: la clave no está");
                return ResultadoDeBusqueda.NoEncontrado(comparaciones, iteracion);
            }

            if (casilla.Estado == EstadoDeCasilla.Borrada)
            {
                Informar(observador, iteracion, posicion, "borrada: se sigue a la siguiente casilla");
                continue;
            }

            comparaciones++;
            bool esIgual = _comparador.Equals(casilla.Clave, clave);
            if (observador is not null)
            {
                string relacion = esIgual ? "es igual a" : "no es igual a";
                Informar(observador, iteracion, posicion, $"{casilla.Clave} {relacion} {clave}");
            }
            if (esIgual)
            {
                return ResultadoDeBusqueda.EncontradoEn(posicion, comparaciones, iteracion);
            }
        }

        // Se recorrió la tabla completa sin hallar una casilla vacía.
        return ResultadoDeBusqueda.NoEncontrado(comparaciones, Capacidad);
    }

    /// <summary>
    /// Recorre desde h(k) buscando dónde colocar la clave y verificando que no esté repetida.
    /// Prefiere la primera casilla borrada del camino, para reaprovechar espacio. O(1/(1−α)²) promedio; O(m) en el peor caso.
    /// </summary>
    private int BuscarCasillaParaInsertar(TClave clave)
    {
        int inicio = Dispersion.Calcular(clave, Capacidad);
        int primeraBorrada = SinCasillaBorrada;

        for (int sondeo = 0; sondeo < Capacidad; sondeo++)
        {
            int posicion = (inicio + sondeo) % Capacidad;
            Casilla casilla = _casillas[posicion];
            switch (casilla.Estado)
            {
                case EstadoDeCasilla.Vacia:
                    // Llegar a una vacía garantiza que la clave no existe más adelante.
                    return primeraBorrada == SinCasillaBorrada ? posicion : primeraBorrada;
                case EstadoDeCasilla.Borrada when primeraBorrada == SinCasillaBorrada:
                    primeraBorrada = posicion;
                    break;
                case EstadoDeCasilla.Ocupada when _comparador.Equals(casilla.Clave, clave):
                    throw new InvalidOperationException($"La clave {clave} ya existe en la tabla.");
            }
        }

        // Sin casillas vacías (todas ocupadas o borradas): solo se llega aquí si hay una borrada,
        // porque el factor de carga máximo menor que 1 impide que la tabla se llene.
        return primeraBorrada != SinCasillaBorrada
            ? primeraBorrada
            : throw new InvalidOperationException("La tabla está llena.");
    }

    /// <summary>
    /// Crece al siguiente primo de 2m + 1 y reinserta solo las casillas ocupadas; las borradas
    /// desaparecen. O(m + n), amortizado O(1) por inserción.
    /// </summary>
    private void Redimensionar()
    {
        Casilla[] anteriores = _casillas;
        _casillas = new Casilla[NumerosPrimos.SiguientePrimo((2 * anteriores.Length) + 1)];
        Cantidad = 0;
        _borradas = 0;
        foreach (Casilla casilla in anteriores)
        {
            if (casilla.Estado == EstadoDeCasilla.Ocupada)
            {
                _casillas[BuscarCasillaParaInsertar(casilla.Clave)] = casilla;
                Cantidad++;
            }
        }
    }

    /// <summary>Cuántas casillas hay de una posición a otra avanzando en círculo; mide qué tan lejos de h(k) quedó una clave. O(1).</summary>
    /// <param name="desde">Casilla inicial h(k).</param>
    /// <param name="hasta">Casilla donde quedó la clave.</param>
    /// <returns>Distancia entre 0 y m − 1.</returns>
    private int DistanciaCircular(int desde, int hasta) => ((hasta - desde) % Capacidad + Capacidad) % Capacidad;

    /// <summary>Texto de una casilla para mostrar la tabla: vacía, borrada o la clave con su casilla inicial. O(1).</summary>
    /// <param name="casilla">Casilla descrita.</param>
    /// <returns>Descripción de la casilla.</returns>
    private string DescribirCasilla(Casilla casilla) => casilla.Estado switch
    {
        EstadoDeCasilla.Vacia => "(vacía)",
        EstadoDeCasilla.Borrada => "(borrada)",
        _ => string.Format(CultureInfo.CurrentCulture, "{0}   [casilla inicial h(k) = {1}]", casilla.Clave, Dispersion.Calcular(casilla.Clave, Capacidad)),
    };

    /// <summary>Describe una casilla sondeada al observador, si lo hay. O(1).</summary>
    /// <param name="observador">Destino de la descripción, o <c>null</c>.</param>
    /// <param name="iteracion">Número de sondeo, desde 1.</param>
    /// <param name="posicion">Casilla sondeada.</param>
    /// <param name="detalle">Qué se encontró en ella.</param>
    private static void Informar(IObservadorDeBusqueda? observador, int iteracion, int posicion, string detalle)
    {
        observador?.AlIterar(iteracion, string.Format(CultureInfo.CurrentCulture, "casilla {0}: {1}", posicion, detalle));
    }

    /// <summary>Una posición del arreglo: clave, valor y estado.</summary>
    private readonly record struct Casilla(TClave Clave, TValor Valor, EstadoDeCasilla Estado);
}
