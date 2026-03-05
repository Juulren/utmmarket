using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Infrastructure.Data;
using utmmarket.Infrastructure.Mappers;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de productos optimizada para Native AOT.
/// Utiliza ADO.NET puro y mapeo manual para evitar la reflexión.
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : IProductRepository
{
    private readonly IDbConnectionFactory _db = dbConnectionFactory;

    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto";
        
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto WHERE ProductoID = @id";
        
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto WHERE SKU = @sku";
        
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@sku", sku);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        var sql = new System.Text.StringBuilder("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto WHERE 1=1");
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql.Append(" AND Nombre LIKE @name");
            parameters.Add(new SqlParameter("@name", $"%{filter.Name}%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sql.Append(" AND SKU = @sku");
            parameters.Add(new SqlParameter("@sku", filter.SKU));
        }

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            sql.Append(" AND Marca LIKE @brand");
            parameters.Add(new SqlParameter("@brand", $"%{filter.Brand}%"));
        }

        if (filter.MinPrice.HasValue)
        {
            sql.Append(" AND Precio >= @minPrice");
            parameters.Add(new SqlParameter("@minPrice", filter.MinPrice.Value));
        }

        if (filter.MaxPrice.HasValue)
        {
            sql.Append(" AND Precio <= @maxPrice");
            parameters.Add(new SqlParameter("@maxPrice", filter.MaxPrice.Value));
        }

        if (filter.OnlyWithStock == true)
        {
            sql.Append(" AND Stock > 0");
        }

        using var command = new SqlCommand(sql.ToString(), connection);
        command.Parameters.AddRange([.. parameters]);

        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<int> AddAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = @"
            INSERT INTO dbo.Producto (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@nombre, @sku, @marca, @precio, @stock);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@nombre", product.Name);
        command.Parameters.AddWithValue("@sku", product.SKU);
        command.Parameters.AddWithValue("@marca", (object?)product.Brand ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", product.Price);
        command.Parameters.AddWithValue("@stock", product.Stock);

        var result = await command.ExecuteScalarAsync(ct);
        return (int)(result ?? 0);
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = @"
            UPDATE dbo.Producto 
            SET Nombre = @nombre, Marca = @marca, Precio = @precio, Stock = @stock 
            WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", product.ProductID);
        command.Parameters.AddWithValue("@nombre", product.Name);
        command.Parameters.AddWithValue("@marca", (object?)product.Brand ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", product.Price);
        command.Parameters.AddWithValue("@stock", product.Stock);

        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateStockAsync(int id, int newStock, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = "UPDATE dbo.Producto SET Stock = @stock WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@stock", newStock);

        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = "DELETE FROM dbo.Producto WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>
    /// Mapeo manual desde SqlDataReader a ProductoEntity para evitar reflexión.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(0), // ProductoID
            reader.GetString(2) // SKU
        )
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
