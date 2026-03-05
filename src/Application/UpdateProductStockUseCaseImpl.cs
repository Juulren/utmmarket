using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async Task ExecuteAsync(int id, int newStock, CancellationToken ct = default)
    {
        if (newStock < 0)
            throw new ArgumentOutOfRangeException(nameof(newStock), "El stock no puede ser negativo.");

        var existing = await repository.GetByIdAsync(id, ct);
        if (existing is null)
            throw new KeyNotFoundException($"Producto con ID {id} no encontrado.");

        await repository.UpdateStockAsync(id, newStock, ct);
    }
}
