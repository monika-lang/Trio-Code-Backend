using JyskApi.Application.Features.Categories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JyskApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        IMediator mediator;

        public CategoryController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories([FromQuery]GetCategoriesQuery request)
        {
            var categories = await mediator.Send(request);
            return new ObjectResult(new
            {
                Status = 200,
                Message = "OK",
                Data = categories
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand request)
        {
            var categoryId = await mediator.Send(request);
            return new ObjectResult(new
            {
                Status = 201,
                Message = "Created",
                Data = categoryId.ToString()
            });
        }
    }
}
