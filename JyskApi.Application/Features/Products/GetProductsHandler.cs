using System;
using JyskApi.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JyskApi.Application.Features.Products;

public record ProductDto(Guid Id, string categoryName, string title, decimal price);
public record GetProductsQuery:IRequest<List<ProductDto>>;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    private readonly IAppDbContext _db;
    public GetProductsHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Products.Include(x => x.Category).AsNoTracking().Select(p => new ProductDto(p.Id, p.Category.Name, p.Title, p.Price)).ToListAsync();
    }
}