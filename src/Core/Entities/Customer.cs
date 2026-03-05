namespace utmmarket.Core.Entities;

/// <summary>
/// Representa un cliente comprador de UTM Market.
/// </summary>
/// <param name="customerId">Identificador único del cliente.</param>
/// <param name="fullName">Nombre completo del cliente.</param>
/// <param name="email">Correo electrónico del cliente.</param>
public sealed class Customer(int customerId, string fullName, string email)
{
    public int CustomerId => customerId;
    public string FullName => fullName;
    
    public string Email
    {
        get => field;
        set => field = (value.Contains('@') && value.Contains('.')) 
            ? value 
            : throw new ArgumentException("Formato de correo inválido. Debe contener '@' y al menos un '.'.");
    } = email;

    public bool IsActive { get; set; } = true;
}
