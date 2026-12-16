namespace Busqueda.Core.Comun;

/// <summary>
/// Resultado de una búsqueda y el trabajo que costó.
/// </summary>
/// <param name="Encontrado">Si la clave está en la estructura.</param>
/// <param name="Posicion">
/// Índice del arreglo (o cubeta de la tabla hash) donde se encontró la clave;
/// <see cref="PosicionNoEncontrada"/> si no está.
/// </param>
/// <param name="Comparaciones">Comparaciones de la clave buscada contra claves guardadas.</param>
/// <param name="Iteraciones">
/// Vueltas del ciclo de búsqueda: posiciones revisadas (secuencial), divisiones del rango
/// (binaria), nodos recorridos (encadenamiento) o casillas sondeadas (direccionamiento abierto).
/// </param>
public readonly record struct ResultadoDeBusqueda(bool Encontrado, int Posicion, long Comparaciones, long Iteraciones)
{
    /// <summary>Valor de <see cref="Posicion"/> cuando la clave no se encontró.</summary>
    public const int PosicionNoEncontrada = -1;

    /// <summary>Crea un resultado positivo. O(1).</summary>
    public static ResultadoDeBusqueda EncontradoEn(int posicion, long comparaciones, long iteraciones) =>
        new(true, posicion, comparaciones, iteraciones);

    /// <summary>Crea un resultado negativo. O(1).</summary>
    public static ResultadoDeBusqueda NoEncontrado(long comparaciones, long iteraciones) =>
        new(false, PosicionNoEncontrada, comparaciones, iteraciones);
}
