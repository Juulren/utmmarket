using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Product product, CancellationToken ct = default)
    {
        var existing = await repository.GetByIdAsync(product.ProductID, ct);
        if (existing is null)
            throw new KeyNotFoundException($"Producto con ID {product.ProductID} no encontrado.");

        await repository.UpdateAsync(product, ct);
    }
}
