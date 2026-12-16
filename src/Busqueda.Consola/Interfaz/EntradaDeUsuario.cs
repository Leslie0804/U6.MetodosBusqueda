using System.Globalization;

namespace Busqueda.Consola.Interfaz;

/// <summary>
/// Lee y valida lo que escribe el usuario. Todo se convierte con TryParse y, si el dato no es
/// válido, se explica el error y se vuelve a preguntar; nunca se lanza una excepción por un
/// dato mal escrito.
/// </summary>
internal sealed class EntradaDeUsuario
{
    private static readonly char[] SeparadoresDeLista = [' ', ',', ';', '\t'];

    private readonly TextReader _lector;
    private readonly TextWriter _salida;

    /// <summary>Crea el lector de datos. O(1).</summary>
    /// <param name="lector">De dónde se lee (normalmente el teclado).</param>
    /// <param name="salida">Dónde se escriben las preguntas y los errores.</param>
    public EntradaDeUsuario(TextReader lector, TextWriter salida)
    {
        _lector = lector;
        _salida = salida;
    }

    /// <summary>Pide un entero dentro de un rango, hasta que el usuario dé uno válido. O(L) por intento, con L la longitud de la línea.</summary>
    /// <param name="pregunta">Texto que se muestra antes de leer.</param>
    /// <param name="minimo">Valor mínimo aceptado.</param>
    /// <param name="maximo">Valor máximo aceptado.</param>
    /// <returns>El entero leído.</returns>
    /// <exception cref="EntradaTerminadaException">Si la entrada se cerró.</exception>
    public int LeerEnteroEnRango(string pregunta, int minimo, int maximo)
    {
        while (true)
        {
            _salida.Write(pregunta);
            string texto = LeerLinea().Trim();
            if (int.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out int valor)
                && valor >= minimo && valor <= maximo)
            {
                return valor;
            }

            Mensajes.Error(_salida, $"\"{texto}\" no es válido. Escribe un número entero entre {minimo} y {maximo}.");
        }
    }

    /// <summary>
    /// Pide una lista de enteros separados por espacios, comas o punto y coma.
    /// Una línea vacía produce una lista vacía. O(L) por intento, con L la longitud de la línea.
    /// </summary>
    /// <param name="pregunta">Texto que se muestra antes de leer.</param>
    /// <param name="maximoDeElementos">Cuántos elementos se aceptan como máximo.</param>
    /// <returns>Los enteros leídos, en el orden escrito.</returns>
    /// <exception cref="EntradaTerminadaException">Si la entrada se cerró.</exception>
    public int[] LeerListaDeEnteros(string pregunta, int maximoDeElementos)
    {
        while (true)
        {
            _salida.Write(pregunta);
            string[] partes = LeerLinea().Split(SeparadoresDeLista, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length > maximoDeElementos)
            {
                Mensajes.Error(_salida, $"Escribiste {partes.Length} números; el máximo es {maximoDeElementos}.");
                continue;
            }

            if (IntentarConvertir(partes, out int[] numeros))
            {
                return numeros;
            }
        }
    }

    /// <summary>Hace una pregunta de sí o no hasta recibir "s" o "n". O(L) por intento.</summary>
    /// <param name="pregunta">Texto de la pregunta (se le agrega " (s/n): ").</param>
    /// <returns><c>true</c> si respondió que sí.</returns>
    /// <exception cref="EntradaTerminadaException">Si la entrada se cerró.</exception>
    public bool Confirmar(string pregunta)
    {
        while (true)
        {
            _salida.Write($"{pregunta} (s/n): ");
            string respuesta = LeerLinea().Trim().ToLowerInvariant();
            if (respuesta is "s" or "si" or "sí")
            {
                return true;
            }

            if (respuesta is "n" or "no")
            {
                return false;
            }

            Mensajes.Error(_salida, "Responde con s (sí) o n (no).");
        }
    }

    /// <summary>Pide un texto; si el usuario solo presiona Enter, se usa el valor indicado. O(L), con L la longitud de la línea.</summary>
    /// <param name="pregunta">Texto que se muestra antes de leer.</param>
    /// <param name="valorPredeterminado">Valor que se usa con una línea vacía.</param>
    /// <returns>El texto escrito, sin espacios al inicio ni al final.</returns>
    public string LeerTextoOPredeterminado(string pregunta, string valorPredeterminado)
    {
        _salida.Write($"{pregunta} [{valorPredeterminado}]: ");
        string texto = LeerLinea().Trim();
        return texto.Length == 0 ? valorPredeterminado : texto;
    }

    /// <summary>Espera a que el usuario presione Enter. O(L), con L la longitud de la línea.</summary>
    public void EsperarEnter()
    {
        _salida.Write("Presiona Enter para continuar...");
        LeerLinea();
    }

    /// <summary>Convierte cada parte a <c>int</c> con TryParse; informa la primera que no sea válida. O(k), con k partes.</summary>
    /// <param name="partes">Textos separados por espacios.</param>
    /// <param name="numeros">Enteros convertidos, si todos fueron válidos.</param>
    /// <returns><c>true</c> si todas las partes son enteros válidos.</returns>
    private bool IntentarConvertir(string[] partes, out int[] numeros)
    {
        numeros = new int[partes.Length];
        for (int indice = 0; indice < partes.Length; indice++)
        {
            if (!int.TryParse(partes[indice], NumberStyles.Integer, CultureInfo.InvariantCulture, out numeros[indice]))
            {
                Mensajes.Error(_salida, $"\"{partes[indice]}\" no es un entero válido (rango: {int.MinValue} a {int.MaxValue}).");
                return false;
            }
        }

        return true;
    }

    /// <summary>Lee una línea; si la entrada se cerró (fin de archivo), lanza la excepción que termina el programa en orden. O(longitud de la línea).</summary>
    /// <returns>La línea leída.</returns>
    /// <exception cref="EntradaTerminadaException">Si ya no hay más entrada.</exception>
    private string LeerLinea() => _lector.ReadLine() ?? throw new EntradaTerminadaException();
}
