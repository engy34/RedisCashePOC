using MediatR;
using RedisCashePOC.Application.Common;

namespace RedisCashePOC.Application.Products.Commands
{
    public sealed record DeleteProductCommand(int Id) : IRequest<Result<bool>>;
}
