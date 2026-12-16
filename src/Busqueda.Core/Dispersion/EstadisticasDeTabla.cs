namespace Busqueda.Core.Dispersion;

/// <summary>Medidas de qué tan bien reparte las claves una tabla.</summary>
/// <param name="Cantidad">Claves guardadas (n).</param>
/// <param name="Capacidad">Cubetas o casillas (m).</param>
/// <param name="CubetasOcupadas">
/// Cubetas con al menos una clave (encadenamiento) o casillas ocupadas (direccionamiento abierto).
/// </param>
/// <param name="Colisiones">
/// Claves que no quedaron en una cubeta propia: en encadenamiento, n menos las cubetas
/// ocupadas; en direccionamiento abierto, las claves desplazadas de su casilla inicial.
/// </param>
/// <param name="LongitudMaxima">Cadena más larga, o mayor número de casillas que hay que sondear para llegar a una clave.</param>
public readonly record struct EstadisticasDeTabla(int Cantidad, int Capacidad, int CubetasOcupadas, int Colisiones, int LongitudMaxima)
{
    /// <summary>Factor de carga α = n / m.</summary>
    public double FactorDeCarga => Capacidad == 0 ? 0 : (double)Cantidad / Capacidad;
}
