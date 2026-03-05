namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Representa la entidad Cliente mapeada directamente de la tabla dbo.Customers.
/// </summary>
public sealed class CustomerEntity(int customerId, string email)
{
    public int CustomerId { get; init; } = customerId;
    public string Email { get; init; } = email;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
