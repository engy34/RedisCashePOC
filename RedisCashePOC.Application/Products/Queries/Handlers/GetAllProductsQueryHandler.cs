using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Application.Interfaces;
using RedisCashePOC.Domain.Entities;

namespace RedisCashePOC.Application.Products.Queries.Handlers
{
    public sealed class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<IReadOnlyList<Product>>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICacheService _cacheService;
        public GetAllProductsQueryHandler(IProductRepository repository, ICacheService cache)
        {
            _productRepository = repository;
            _cacheService = cache;

        }
        public async Task<Result<IReadOnlyList<Product>>> Handle(GetAllProductsQuery request, CancellationToken ct)
        {
            var products = await _cacheService.GetOrSetAsync(
                key: CasheKeys.ProductList(),
                factory: () => _productRepository.GetAllAsync()!,
                expiry: TimeSpan.FromMinutes(5),
                ct: ct);

            return Result<IReadOnlyList<Product>>.Success(products);
        }
    }
}
