namespace Busqueda.Consola.Opciones;

/// <summary>Una opción del menú principal.</summary>
internal interface IOpcionDeMenu
{
    /// <summary>Texto que aparece en el menú.</summary>
    string Titulo { get; }

    /// <summary>Realiza la acción de la opción.</summary>
    void Ejecutar();
}
