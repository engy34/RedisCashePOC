using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Application.Interfaces;
using RedisCashePOC.Domain.Events;

namespace RedisCashePOC.Application.Products.Commands.Handlers
{
    public sealed class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<bool>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICacheService _cacheService;
        private readonly IEventPublisher _eventPublisher;

        public DeleteProductCommandHandler(IProductRepository repository, ICacheService cache, IEventPublisher eventPublisher)
        {
            _productRepository = repository;
            _cacheService = cache;
            _eventPublisher = eventPublisher;
        }
        public async Task<Result<bool>> Handle(DeleteProductCommand request, CancellationToken ct)
        {
            await _productRepository.DeleteAsync(request.Id);

            // Bulk invalidate all product-related cache keys
            await _cacheService.InvalidateByPatternAsync(CasheKeys.ProductPattern());

            await _eventPublisher.PublishAsync(new ProductDeletedEvent(request.Id, DateTime.UtcNow));

            return Result<bool>.Success(true);
        }
    }
}
