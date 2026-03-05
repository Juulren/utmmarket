using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Caso de uso para obtener la lista de todos los clientes.
/// </summary>
public interface IListCustomersUseCase
{
    /// <summary>
    /// Ejecuta la obtención de todos los clientes.
    /// </summary>
    /// <returns>Lista de todos los clientes registrados.</returns>
    Task<IEnumerable<Customer>> ExecuteAsync();
}
