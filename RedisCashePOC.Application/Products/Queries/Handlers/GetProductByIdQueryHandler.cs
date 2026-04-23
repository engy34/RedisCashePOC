using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Application.Interfaces;
using RedisCashePOC.Domain.Entities;

namespace RedisCashePOC.Application.Products.Queries.Handlers
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result<Product>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICacheService _cacheService;

        public GetProductByIdQueryHandler(IProductRepository productRepository, ICacheService cacheService)
        {
            _productRepository = productRepository;
            _cacheService = cacheService;
        }
        public async Task<Result<Product>> Handle(GetProductByIdQuery request, CancellationToken ct)
        {   // cashe-asside pattern (save in db if failed)
            var product = await _cacheService.GetOrSetAsync(key: CasheKeys.Product(request.Id),
               factory: () => _productRepository.GetByIdAsync(request.Id)!,
               expiry: TimeSpan.FromMinutes(10), ct: ct);

            return product is null
                ? Result<Product>.Failure($"Product {request.Id} not found.")
                : Result<Product>.Success(product);

        }
    }
}
