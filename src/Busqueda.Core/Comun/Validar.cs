using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Busqueda.Core.Comun;

/// <summary>
/// Validaciones de argumentos con mensajes en español. Se centralizan aquí para que todas las
/// clases reporten los errores de la misma forma y el código de cada algoritmo quede limpio.
/// </summary>
internal static class Validar
{
    /// <summary>
    /// Lanza <see cref="ArgumentNullException"/> si el valor es nulo. Es genérico para que, con
    /// tipos por valor como int, la comprobación no convierta el valor a objeto (sin costo). O(1).
    /// </summary>
    public static void NoNulo<T>(
        [NotNull] T valor,
        [CallerArgumentExpression(nameof(valor))] string? nombre = null)
    {
        if (valor is null)
        {
            throw new ArgumentNullException(nombre, $"El argumento '{nombre}' no puede ser nulo.");
        }
    }

    /// <summary>Lanza <see cref="ArgumentOutOfRangeException"/> si el valor es menor que el mínimo. O(1).</summary>
    public static void MayorOIgualA(
        long valor,
        long minimo,
        [CallerArgumentExpression(nameof(valor))] string? nombre = null)
    {
        if (valor < minimo)
        {
            throw new ArgumentOutOfRangeException(nombre, valor, $"El valor de '{nombre}' debe ser mayor o igual a {minimo}.");
        }
    }

    /// <summary>Lanza <see cref="ArgumentException"/> si la ruta es nula, vacía o solo tiene espacios. O(1).</summary>
    public static void RutaConTexto(
        [NotNull] string? ruta,
        [CallerArgumentExpression(nameof(ruta))] string? nombre = null)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new ArgumentException($"La ruta '{nombre}' no puede estar vacía.", nombre);
        }
    }
}
