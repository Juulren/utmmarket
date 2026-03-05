using utmmarket.Core.Entities;

namespace utmmarket.Core.Repositories;

/// <summary>
/// Contrato de persistencia para la gestión de clientes.
/// </summary>
public interface ICustomerRepository
{
    Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(Customer customer, CancellationToken ct = default);
    Task<IEnumerable<Customer>> GetAllAsync(CancellationToken ct = default);
}
