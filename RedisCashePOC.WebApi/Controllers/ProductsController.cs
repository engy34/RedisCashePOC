using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RedisCashePOC.Application.Products.Commands;
using RedisCashePOC.Application.Products.Queries;

namespace RedisCashePOC.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator) => _mediator = mediator;
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetProductByIdQuery(id), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAllProductsQuery(), ct);
            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
                : BadRequest(result.Error);
        }

        [HttpPut("{id:int}/price")]
        public async Task<IActionResult> UpdatePrice(
            int id,
            [FromBody] decimal newPrice,
            CancellationToken ct)
        {
            var result = await _mediator.Send(new UpdateProductPriceCommand(id, newPrice), ct);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new DeleteProductCommand(id), ct);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }
    }
}
