using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Application.Interfaces;
using RedisCashePOC.Domain.Events;

namespace RedisCashePOC.Application.Products.Commands.Handlers
{
    public sealed class UpdateProductPriceCommandHandler : IRequestHandler<UpdateProductPriceCommand, Result<bool>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICacheService _cacheService;
        private readonly IEventPublisher _eventPublisher;

        public UpdateProductPriceCommandHandler(IProductRepository repository, ICacheService cache, IEventPublisher eventPublisher)
        {
            _productRepository = repository;
            _cacheService = cache;
            _eventPublisher = eventPublisher;
        }

        public async Task<Result<bool>> Handle(UpdateProductPriceCommand request, CancellationToken ct)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);
            if (product is null)
                return Result<bool>.Failure($"Product {request.Id} not found.");


            product.UpdatePrice(request.NewPrice);

            // Write-Through: DB first, then cache
            await _productRepository.UpdateAsync(product);
            await _cacheService.SetAsync(CasheKeys.Product(product.Id), product, TimeSpan.FromMinutes(10));
            await _cacheService.RemoveAsync(CasheKeys.ProductList());

            await _eventPublisher.PublishAsync(new ProductUpdatedEvent(product.Id, DateTime.UtcNow));

            return Result<bool>.Success(true);
        }
    }
}