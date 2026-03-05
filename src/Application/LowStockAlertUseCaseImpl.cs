using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementación del caso de uso para alertar sobre stock bajo.
/// </summary>
/// <param name="productRepository">Repositorio de productos.</param>
public sealed class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    private readonly IProductRepository _productRepository = productRepository;

    public async IAsyncEnumerable<Product> ExecuteAsync(int threshold)
    {
        await foreach (var product in _productRepository.GetAllAsync())
        {
            if (product.Stock <= threshold)
            {
                yield return product;
            }
        }
    }
}
