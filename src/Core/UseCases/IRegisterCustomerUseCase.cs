namespace utmmarket.Core.UseCases;

/// <summary>
/// Caso de uso para registrar un nuevo cliente en el sistema.
/// </summary>
public interface IRegisterCustomerUseCase
{
    /// <summary>
    /// Ejecuta el registro de un cliente.
    /// </summary>
    /// <param name="fullName">Nombre completo del cliente.</param>
    /// <param name="email">Correo electrónico del cliente.</param>
    /// <returns>Verdadero si el registro fue exitoso, falso si el email ya existe.</returns>
    Task<bool> ExecuteAsync(string fullName, string email);
}
