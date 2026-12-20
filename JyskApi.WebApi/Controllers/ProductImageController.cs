using JyskApi.Application.Features.ProductImages;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JyskApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        IMediator mediator;

        public ProductImageController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery]GetProductImagesQuery request)
        {
            var productImages = await mediator.Send(request);
            return new ObjectResult(new
            {
                Status = 200,
                Message = "Ok",
                Data = productImages
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductImageCommand request)
        {
            var productImageId = await mediator.Send(request);
            return new ObjectResult(new
            {
                Status = 201,
                Message = "Created",
                Data = productImageId.ToString()
            });
        }
    }
}
