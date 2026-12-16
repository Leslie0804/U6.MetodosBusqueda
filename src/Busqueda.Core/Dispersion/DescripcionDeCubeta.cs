namespace Busqueda.Core.Dispersion;

/// <summary>Contenido de una cubeta, en texto, para mostrar la tabla.</summary>
/// <param name="Indice">Número de cubeta o casilla.</param>
/// <param name="Contenido">Claves que contiene o su estado.</param>
public readonly record struct DescripcionDeCubeta(int Indice, string Contenido);
