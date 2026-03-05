using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementación del caso de uso para registrar un cliente.
/// </summary>
/// <param name="customerRepository">Repositorio de clientes.</param>
public sealed class RegisterCustomerUseCaseImpl(ICustomerRepository customerRepository) : IRegisterCustomerUseCase
{
    private readonly ICustomerRepository _customerRepository = customerRepository;

    public async Task<bool> ExecuteAsync(string fullName, string email)
    {
        var existing = await _customerRepository.GetByEmailAsync(email);
        if (existing is not null)
        {
            return false;
        }

        var newCustomer = new Customer(0, fullName, email)
        {
            IsActive = true
        };

        await _customerRepository.AddAsync(newCustomer);
        return true;
    }
}
