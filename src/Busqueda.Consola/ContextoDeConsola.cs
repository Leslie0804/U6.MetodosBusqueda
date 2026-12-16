using Busqueda.Consola.Interfaz;

namespace Busqueda.Consola;

/// <summary>Lo que comparten todas las opciones del menú.</summary>
/// <param name="Entrada">Lectura validada de datos.</param>
/// <param name="Salida">Dónde se escribe.</param>
/// <param name="Vista">Dibuja arreglos con sus índices.</param>
internal sealed record ContextoDeConsola(EntradaDeUsuario Entrada, TextWriter Salida, VistaDeArreglo Vista);
