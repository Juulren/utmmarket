using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementación del caso de uso para listar todos los clientes.
/// </summary>
/// <param name="customerRepository">Repositorio de clientes.</param>
public sealed class ListCustomersUseCaseImpl(ICustomerRepository customerRepository) : IListCustomersUseCase
{
    private readonly ICustomerRepository _customerRepository = customerRepository;

    public async Task<IEnumerable<Customer>> ExecuteAsync()
    {
        return await _customerRepository.GetAllAsync();
    }
}
