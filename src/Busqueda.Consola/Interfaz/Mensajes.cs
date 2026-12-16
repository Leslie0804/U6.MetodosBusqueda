namespace Busqueda.Consola.Interfaz;

/// <summary>
/// Mensajes con prefijo de texto en lugar de colores, para que se distingan aun cuando la
/// salida se redirige a un archivo o se imprime.
/// </summary>
internal static class Mensajes
{
    /// <summary>Escribe un mensaje de operación exitosa: "[OK] ...". O(1).</summary>
    public static void Exito(TextWriter salida, string texto) => salida.WriteLine($"[OK] {texto}");

    /// <summary>Escribe un mensaje de error: "[ERROR] ...". O(1).</summary>
    public static void Error(TextWriter salida, string texto) => salida.WriteLine($"[ERROR] {texto}");

    /// <summary>Escribe un aviso informativo: "[AVISO] ...". O(1).</summary>
    public static void Aviso(TextWriter salida, string texto) => salida.WriteLine($"[AVISO] {texto}");

    /// <summary>
    /// Devuelve el mensaje de una excepción solo en español. .NET agrega por su cuenta, en
    /// inglés, el nombre del parámetro ("(Parameter 'x')") y el valor recibido ("Actual value
    /// was ..."); esa parte se quita porque el mensaje propio ya incluye ambos datos.
    /// Como "Actual value" aparece después de "(Parameter ...)", basta con cortar ahí. O(longitud del mensaje).
    /// </summary>
    public static string DescribirError(Exception error) => error is ArgumentException { ParamName: not null } argumento
        ? QuitarSufijo(argumento.Message, argumento.ParamName)
        : error.Message;

    /// <summary>Escribe un título de sección subrayado. O(1).</summary>
    public static void Titulo(TextWriter salida, string texto)
    {
        salida.WriteLine();
        salida.WriteLine(texto);
        salida.WriteLine(new string('-', texto.Length));
    }

    /// <summary>Quita el sufijo en inglés " (Parameter 'x')" que .NET agrega a los mensajes de argumentos. O(longitud del mensaje).</summary>
    /// <param name="mensaje">Mensaje original de la excepción.</param>
    /// <param name="nombreDelParametro">Nombre del parámetro que aparece en el sufijo.</param>
    /// <returns>El mensaje sin el sufijo.</returns>
    private static string QuitarSufijo(string mensaje, string nombreDelParametro)
    {
        string sufijo = $" (Parameter '{nombreDelParametro}')";
        int posicion = mensaje.IndexOf(sufijo, StringComparison.Ordinal);
        return posicion >= 0 ? mensaje[..posicion] : mensaje;
    }
}
