using utmmarket.Core.Entities;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático para la entidad Customer.
/// </summary>
public static class CustomerMapper
{
    public static Customer ToDomain(this CustomerEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new Customer(entity.CustomerId, entity.FullName, entity.Email)
        {
            IsActive = entity.IsActive
        };
    }

    public static CustomerEntity ToEntity(this Customer domain)
    {
        ArgumentNullException.ThrowIfNull(domain);
        return new CustomerEntity(domain.CustomerId, domain.Email)
        {
            FullName = domain.FullName,
            IsActive = domain.IsActive
        };
    }
}
