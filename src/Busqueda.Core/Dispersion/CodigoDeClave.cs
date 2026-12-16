using Busqueda.Core.Comun;

namespace Busqueda.Core.Dispersion;

/// <summary>Obtiene un código entero sin signo para cualquier clave.</summary>
internal static class CodigoDeClave
{
    /// <summary>Para int devuelve el mismo valor (reinterpretado sin signo). O(1).</summary>
    public static uint Obtener<TClave>(TClave clave)
    {
        Validar.NoNulo(clave);
        return unchecked((uint)EqualityComparer<TClave>.Default.GetHashCode(clave));
    }
}
