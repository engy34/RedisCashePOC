using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Domain.Entities;

namespace RedisCashePOC.Application.Products.Queries
{
    public sealed record GetProductByIdQuery(int Id) : IRequest<Result<Product>>;
}
