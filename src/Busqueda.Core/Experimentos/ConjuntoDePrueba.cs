namespace Busqueda.Core.Experimentos;

/// <summary>Datos de un experimento: el conjunto donde se busca y las claves que se buscan.</summary>
/// <param name="Datos">N enteros distintos en orden aleatorio.</param>
/// <param name="ClavesExistentes">Claves tomadas de <paramref name="Datos"/> (búsquedas exitosas).</param>
/// <param name="ClavesInexistentes">Claves del mismo rango que NO están en los datos (búsquedas fallidas).</param>
public sealed record ConjuntoDePrueba(int[] Datos, int[] ClavesExistentes, int[] ClavesInexistentes);
