using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class GetAllProductsUseCaseImpl(IProductRepository repository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default) 
        => repository.GetAllAsync(ct);
}
