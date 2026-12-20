using JyskApi.Application.Features.Products;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JyskApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        IMediator mediator;

        public ProductController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery]GetProductsQuery request)
        {
            var products = await mediator.Send(request);
            return new ObjectResult(new
            {
                Status = 200,
                Message = "Ok",
                Data = products
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand request)
        {
            var productId = await mediator.Send(request);
            return new ObjectResult(new
            {
                Status = 201,
                Message = "Created",
                Data = productId.ToString()
            });
        }
    }
}
