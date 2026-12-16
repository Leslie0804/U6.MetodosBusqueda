namespace Busqueda.Core.Dispersion;

/// <summary>
/// Método de la división: h(k) = k mod m. Es el más simple y rápido. Funciona bien cuando m es
/// un número primo alejado de potencias de 2. Si m comparte factores con un patrón de las
/// claves (por ejemplo, m = 10 000 y claves múltiplos de 100), muchas claves caen en las mismas
/// cubetas y las colisiones se disparan.
/// </summary>
/// <typeparam name="TClave">Tipo de las claves; se usa su código hash (para int, el propio valor).</typeparam>
public sealed class DispersionPorDivision<TClave> : IFuncionDeDispersion<TClave>
{
    /// <inheritdoc />
    public string Nombre => "División (k mod m)";

    /// <summary>Calcula k mod m. O(1).</summary>
    /// <param name="clave">Clave que se dispersa.</param>
    /// <param name="capacidad">Número de cubetas m.</param>
    /// <returns>Un índice entre 0 y m - 1.</returns>
    public int Calcular(TClave clave, int capacidad)
    {
        uint codigo = CodigoDeClave.Obtener(clave);
        // Con aritmética sin signo, las claves negativas también dan un residuo entre 0 y m - 1.
        return (int)(codigo % (uint)capacidad);
    }
}
