using MediatR;

namespace CqrsApi.Application.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<List<ProductDto>>;
