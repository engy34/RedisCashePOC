using MediatR;
using RedisCashePOC.Application.Common;
using RedisCashePOC.Domain.Entities;

namespace RedisCashePOC.Application.Products.Queries
{
    public sealed record GetAllProductsQuery : IRequest<Result<IReadOnlyList<Product>>>;
}
