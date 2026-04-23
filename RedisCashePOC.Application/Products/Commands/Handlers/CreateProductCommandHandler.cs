using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Application.Interfaces;
using RedisCashePOC.Domain.Entities;

namespace RedisCashePOC.Application.Products.Commands.Handlers
{
    public sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Product>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICacheService _cacheService;
        private readonly IEventPublisher _eventPublisher;
        public CreateProductCommandHandler(IProductRepository repository, ICacheService cache, IEventPublisher eventPublisher)
        {
            _productRepository = repository;
            _cacheService = cache;
            _eventPublisher = eventPublisher;
        }
        public async Task<Result<Product>> Handle(CreateProductCommand request, CancellationToken ct)
        {
            var product = Product.Create(request.Id, request.Name, request.Price, request.Stock);

            await _productRepository.AddAsync(product);

            // 3.(Write-Through)
            await _cacheService.SetAsync(
                key: CasheKeys.Product(product.Id),
                value: product,
                expiry: TimeSpan.FromMinutes(10)
               );

            // 4. remove cashe after data base update
            await _cacheService.RemoveAsync(CasheKeys.ProductList());

            // 5. PATTERN: Pub/Sub 
            await _eventPublisher.PublishAsync(  new ProductCreatedEvent(product.Id, product.Name, DateTime.UtcNow));

            return Result<Product>.Success(product);
        }

    }
}
