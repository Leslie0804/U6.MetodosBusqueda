using Busqueda.Core.Comun;

namespace Busqueda.Core.Dispersion;

/// <summary>
/// Utilidades para elegir el tamaño de una tabla hash. Con el método de la división conviene
/// que el número de cubetas sea primo, para que el residuo dependa de todos los dígitos de la
/// clave y no solo de los últimos.
/// </summary>
public static class NumerosPrimos
{
    private const int PrimerPrimo = 2;

    /// <summary>Indica si un número es primo, probando divisores hasta su raíz. O(√n).</summary>
    /// <param name="numero">Número que se revisa.</param>
    /// <returns><c>true</c> si es primo.</returns>
    public static bool EsPrimo(int numero)
    {
        if (numero < PrimerPrimo)
        {
            return false;
        }

        if (numero % 2 == 0)
        {
            return numero == 2;
        }

        // Basta probar divisores impares hasta √n: si n = a · b, uno de los dos es ≤ √n.
        for (long divisor = 3; divisor * divisor <= numero; divisor += 2)
        {
            if (numero % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Devuelve el menor primo mayor o igual que el número indicado. O(√n) por candidato.</summary>
    /// <param name="minimo">Valor mínimo aceptado (al menos 0).</param>
    /// <returns>Un número primo ≥ minimo.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si el mínimo es negativo.</exception>
    public static int SiguientePrimo(int minimo)
    {
        Validar.MayorOIgualA(minimo, 0);
        int candidato = Math.Max(minimo, PrimerPrimo);
        while (!EsPrimo(candidato))
        {
            candidato++;
        }

        return candidato;
    }
}
