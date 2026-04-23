using MediatR;
using RedisCashePOC.Application.Common;

namespace RedisCashePOC.Application.Products.Commands
{
    public sealed record UpdateProductPriceCommand(int Id, decimal NewPrice) : IRequest<Result<bool>>;
}
