using Microsoft.Data.SqlClient;
using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Infrastructure.Data;
using utmmarket.Infrastructure.Mappers;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Repositories;

/// <summary>
/// Implementación ADO.NET del repositorio de clientes.
/// </summary>
public sealed class CustomerRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : ICustomerRepository
{
    private readonly IDbConnectionFactory _db = dbConnectionFactory;

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = "SELECT CustomerId, FullName, Email, IsActive FROM dbo.Customers WHERE Email = @email";
        
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", email);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task AddAsync(Customer customer, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = @"
            INSERT INTO dbo.Customers (FullName, Email, IsActive)
            VALUES (@fullName, @email, @isActive)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@fullName", customer.FullName);
        command.Parameters.AddWithValue("@email", customer.Email);
        command.Parameters.AddWithValue("@isActive", customer.IsActive);

        try
        {
            await command.ExecuteNonQueryAsync(ct);
        }
        catch (SqlException ex)
        {
            throw new Exception("Error al insertar el cliente en la base de datos.", ex);
        }
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_db.Create();
        const string sql = "SELECT CustomerId, FullName, Email, IsActive FROM dbo.Customers ORDER BY FullName";
        
        using var command = new SqlCommand(sql, connection);
        var customers = new List<Customer>();

        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            customers.Add(MapFromReader(reader).ToDomain());
        }

        return customers;
    }

    private static CustomerEntity MapFromReader(SqlDataReader reader)
    {
        return new CustomerEntity(reader.GetInt32(0), reader.GetString(2))
        {
            FullName = reader.GetString(1),
            IsActive = reader.GetBoolean(3)
        };
    }
}
