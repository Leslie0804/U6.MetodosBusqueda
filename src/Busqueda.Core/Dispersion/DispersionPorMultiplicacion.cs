namespace Busqueda.Core.Dispersion;

/// <summary>
/// Método de la multiplicación (Knuth): h(k) = ⌊m · frac(k · A)⌋, con A = (√5 - 1) / 2. Toma la
/// parte fraccionaria del producto, que mezcla todos los dígitos de la clave, así que es poco
/// sensible a la elección de m y a los patrones en las claves.
/// </summary>
/// <typeparam name="TClave">Tipo de las claves; se usa su código hash.</typeparam>
public sealed class DispersionPorMultiplicacion<TClave> : IFuncionDeDispersion<TClave>
{
    /// <summary>Constante recomendada por Knuth: el inverso de la razón áurea.</summary>
    public static readonly double ConstanteDeKnuth = (Math.Sqrt(5) - 1) / 2;

    /// <inheritdoc />
    public string Nombre => "Multiplicación (Knuth)";

    /// <summary>Calcula ⌊m · frac(k · A)⌋. O(1).</summary>
    /// <param name="clave">Clave que se dispersa.</param>
    /// <param name="capacidad">Número de cubetas m.</param>
    /// <returns>Un índice entre 0 y m - 1.</returns>
    public int Calcular(TClave clave, int capacidad)
    {
        double producto = CodigoDeClave.Obtener(clave) * ConstanteDeKnuth;
        double parteFraccionaria = producto - Math.Floor(producto);
        int indice = (int)(parteFraccionaria * capacidad);
        // Protección ante el redondeo: la fracción es menor que 1, pero el producto en coma
        // flotante podría dar exactamente m en casos extremos.
        return Math.Min(indice, capacidad - 1);
    }
}
