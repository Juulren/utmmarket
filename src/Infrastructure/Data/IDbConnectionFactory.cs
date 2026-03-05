using System.Data;

namespace utmmarket.Infrastructure.Data;

/// <summary>
/// Contrato para la creación de conexiones a la base de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y abre una nueva conexión a la base de datos.
    /// </summary>
    /// <returns>Una instancia de <see cref="IDbConnection"/>.</returns>
    IDbConnection Create();
}
