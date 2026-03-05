using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public async Task<int> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        var existing = await repository.GetBySkuAsync(product.SKU, ct);
        if (existing is not null)
            throw new InvalidOperationException($"El SKU '{product.SKU}' ya existe en el sistema.");

        return await repository.AddAsync(product, ct);
    }
}
