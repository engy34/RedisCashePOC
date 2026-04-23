using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Domain.Entities;

namespace RedisCashePOC.Application.Products.Commands
{
    public sealed record CreateProductCommand(int Id, string Name, decimal Price, int Stock) : IRequest<Result<Product>>;
}
