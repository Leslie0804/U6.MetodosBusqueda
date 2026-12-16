using Busqueda.Core.Dispersion;

namespace Busqueda.Core.Experimentos;

/// <summary>Un renglón del experimento de colisiones.</summary>
/// <param name="Claves">Tipo de claves: aleatorias o con patrón.</param>
/// <param name="Dispersion">Función de dispersión.</param>
/// <param name="Capacidad">Número de cubetas m.</param>
/// <param name="CapacidadEsPrima">Si m es primo.</param>
/// <param name="Estadisticas">Cubetas ocupadas, colisiones y cadena más larga.</param>
/// <param name="IteracionesExitosaPromedio">Nodos revisados al buscar cada clave guardada.</param>
/// <param name="IteracionesFallidaPromedio">Nodos revisados al buscar claves inexistentes del mismo tipo.</param>
public sealed record ResultadoDeColisiones(
    string Claves,
    string Dispersion,
    int Capacidad,
    bool CapacidadEsPrima,
    EstadisticasDeTabla Estadisticas,
    double IteracionesExitosaPromedio,
    double IteracionesFallidaPromedio);
