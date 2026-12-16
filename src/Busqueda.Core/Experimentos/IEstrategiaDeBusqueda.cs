using Busqueda.Core.Comun;

namespace Busqueda.Core.Experimentos;

/// <summary>
/// Adaptador que permite al experimento tratar igual a las tres técnicas: primero se prepara la
/// estructura (ordenar o construir la tabla) y después se hacen muchas búsquedas sobre ella.
/// </summary>
public interface IEstrategiaDeBusqueda
{
    /// <summary>Nombre de la técnica, con su factor de carga si aplica.</summary>
    string Nombre { get; }

    /// <summary>Factor de carga de la tabla; <see cref="double.NaN"/> para las búsquedas en arreglos.</summary>
    double FactorDeCarga { get; }

    /// <summary>Construye la estructura de búsqueda a partir de los datos. Se cronometra aparte.</summary>
    /// <param name="datos">Enteros distintos en orden aleatorio; no se modifican.</param>
    void Preparar(int[] datos);

    /// <summary>Busca una clave en la estructura preparada.</summary>
    /// <param name="clave">Clave buscada.</param>
    /// <returns>Resultado con comparaciones e iteraciones.</returns>
    ResultadoDeBusqueda Buscar(int clave);

    /// <summary>Confirma que un resultado positivo apunta de verdad a la clave buscada.</summary>
    /// <param name="resultado">Resultado de <see cref="Buscar"/>.</param>
    /// <param name="clave">Clave que se buscó.</param>
    /// <returns><c>true</c> si la posición o cubeta contiene la clave.</returns>
    bool ConfirmarHallazgo(ResultadoDeBusqueda resultado, int clave);

    /// <summary>Iteraciones promedio que predice la teoría.</summary>
    /// <param name="cantidad">N, número de datos.</param>
    /// <param name="exitosa">Si la búsqueda es de una clave que existe.</param>
    /// <returns>El valor esperado.</returns>
    double IteracionesTeoricas(int cantidad, bool exitosa);
}
