using System.Globalization;

namespace Busqueda.Consola.Interfaz;

/// <summary>
/// Dibuja un arreglo en texto con el índice de cada posición encima de su valor:
/// <code>
///   Índice |   0   1   2   3
///   Valor  |  34  12   5  90
/// </code>
/// Los arreglos largos se muestran por renglones de 10, y los muy largos solo con sus
/// primeros y últimos elementos.
/// </summary>
internal sealed class VistaDeArreglo
{
    private const int ElementosPorRenglon = 10;
    private const int LimiteParaMostrarCompleto = 40;
    private const int ElementosEnCadaExtremo = 10;
    private const int AnchoMinimoDeColumna = 3;
    private const string Sangria = "  ";

    private readonly TextWriter _salida;

    /// <summary>Crea la vista sobre una salida de texto. O(1).</summary>
    /// <param name="salida">Dónde se dibuja el arreglo.</param>
    public VistaDeArreglo(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Dibuja el arreglo con sus índices. O(n) si n ≤ 40; O(1) en otro caso.</summary>
    /// <param name="datos">Elementos que se dibujan.</param>
    public void Mostrar(ReadOnlySpan<int> datos)
    {
        if (datos.IsEmpty)
        {
            _salida.WriteLine($"{Sangria}(arreglo vacío: 0 elementos)");
            return;
        }

        if (datos.Length <= LimiteParaMostrarCompleto)
        {
            MostrarPorRenglones(datos, indiceInicial: 0);
            return;
        }

        int indiceDelFinal = datos.Length - ElementosEnCadaExtremo;
        MostrarPorRenglones(datos[..ElementosEnCadaExtremo], indiceInicial: 0);
        _salida.WriteLine($"{Sangria}... {indiceDelFinal - ElementosEnCadaExtremo} elementos sin mostrar ...");
        MostrarPorRenglones(datos[indiceDelFinal..], indiceDelFinal);
    }

    /// <summary>Divide los datos en renglones de ancho fijo y dibuja cada uno con sus índices. O(n).</summary>
    /// <param name="datos">Elementos que se dibujan.</param>
    /// <param name="indiceInicial">Índice real del primer elemento.</param>
    private void MostrarPorRenglones(ReadOnlySpan<int> datos, int indiceInicial)
    {
        int ancho = CalcularAnchoDeColumna(datos, indiceInicial);
        for (int desplazamiento = 0; desplazamiento < datos.Length; desplazamiento += ElementosPorRenglon)
        {
            int cantidad = Math.Min(ElementosPorRenglon, datos.Length - desplazamiento);
            MostrarRenglon(datos.Slice(desplazamiento, cantidad), indiceInicial + desplazamiento, ancho);
        }
    }

    /// <summary>Dibuja un renglón: la fila de índices arriba y la de valores abajo, alineadas. O(k), con k elementos del renglón.</summary>
    /// <param name="datos">Elementos del renglón.</param>
    /// <param name="primerIndice">Índice real del primer elemento del renglón.</param>
    /// <param name="ancho">Ancho de cada columna.</param>
    private void MostrarRenglon(ReadOnlySpan<int> datos, int primerIndice, int ancho)
    {
        _salida.Write($"{Sangria}Índice |");
        for (int posicion = 0; posicion < datos.Length; posicion++)
        {
            _salida.Write(Formatear(primerIndice + posicion, ancho));
        }

        _salida.WriteLine();
        _salida.Write($"{Sangria}Valor  |");
        foreach (int valor in datos)
        {
            _salida.Write(Formatear(valor, ancho));
        }

        _salida.WriteLine();
    }

    /// <summary>Todas las columnas usan el ancho del texto más largo, para que queden alineadas. O(n).</summary>
    private static int CalcularAnchoDeColumna(ReadOnlySpan<int> datos, int indiceInicial)
    {
        int ancho = Math.Max(AnchoMinimoDeColumna, Formatear(indiceInicial + datos.Length - 1, 0).Length);
        foreach (int valor in datos)
        {
            ancho = Math.Max(ancho, Formatear(valor, 0).Length);
        }

        // Un espacio de separación entre columnas.
        return ancho + 1;
    }

    /// <summary>Alinea un número a la derecha en el ancho de columna. O(d), con d dígitos.</summary>
    /// <param name="valor">Número que se escribe.</param>
    /// <param name="ancho">Ancho de la columna.</param>
    /// <returns>El número con espacios a la izquierda.</returns>
    private static string Formatear(int valor, int ancho) =>
        valor.ToString(CultureInfo.InvariantCulture).PadLeft(ancho);
}
