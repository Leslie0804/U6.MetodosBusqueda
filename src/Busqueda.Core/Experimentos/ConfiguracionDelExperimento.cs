namespace Busqueda.Core.Experimentos;

/// <summary>Qué tamaños se prueban y cuántas búsquedas se hacen con cada uno.</summary>
/// <param name="Tamanos">Valores de N.</param>
/// <param name="BusquedasExitosas">Claves existentes que se buscan por tamaño.</param>
/// <param name="BusquedasFallidas">Claves inexistentes que se buscan por tamaño.</param>
/// <param name="Semilla">Semilla del generador.</param>
public sealed record ConfiguracionDelExperimento(IReadOnlyList<int> Tamanos, int BusquedasExitosas, int BusquedasFallidas, int Semilla)
{
    /// <summary>Configuración del reporte: N de 1 000 a 1 000 000, 1 000 búsquedas de cada tipo.</summary>
    public static ConfiguracionDelExperimento Completa { get; } =
        new([1_000, 10_000, 100_000, 1_000_000], 1_000, 1_000, GeneradorDeClaves.SemillaPredeterminada);

    /// <summary>Versión corta para demostraciones: N = 1 000 y 10 000, 200 búsquedas de cada tipo.</summary>
    public static ConfiguracionDelExperimento Rapida { get; } =
        new([1_000, 10_000], 200, 200, GeneradorDeClaves.SemillaPredeterminada);
}
