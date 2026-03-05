using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace utmmarket.Infrastructure.Data;

/// <summary>
/// Factoría para gestionar conexiones SQL Server optimizada para .NET 10.
/// </summary>
public sealed class SqlConnectionFactory(IOptions<DatabaseOptions> options) : IDbConnectionFactory
{
    private readonly DatabaseOptions _options = options.Value;

    /// <summary>
    /// Cadena de conexión validada mediante lógica de opciones y C# 14 'field'.
    /// </summary>
    public string ConnectionString 
    { 
        get => field ?? _options.DefaultConnection;
        init => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("La cadena de conexión no puede estar vacía.") 
            : value;
    }

    public IDbConnection Create()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}
