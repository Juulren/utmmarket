using System.ComponentModel.DataAnnotations;

namespace utmmarket.Infrastructure.Data;

/// <summary>
/// Opciones de configuración para la base de datos.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    [Required(ErrorMessage = "La cadena de conexión 'DefaultConnection' es obligatoria.")]
    public string DefaultConnection { get; init; } = string.Empty;
}
