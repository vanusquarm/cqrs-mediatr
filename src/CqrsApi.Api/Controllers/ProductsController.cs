using CqrsApi.Application.Products.Commands.CreateProduct;
using CqrsApi.Application.Products.Queries.GetProducts;
using Microsoft.AspNetCore.Mvc;

namespace CqrsApi.Api.Controllers;

public class ProductsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> Get()
    {
        return await Mediator.Send(new GetProductsQuery());
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateProductCommand command)
    {
        return await Mediator.Send(command);
    }
}
