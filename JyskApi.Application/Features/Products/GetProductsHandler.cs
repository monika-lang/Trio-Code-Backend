using System;
using JyskApi.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JyskApi.Application.Features.Products;

public record ProductDto(Guid Id, string categoryName, string title, decimal price);
public record GetCategoriesQuery:IRequest<List<ProductDto>>;

public class GetCategoriesHandler : IRequestHandler<GetCategoriesQuery, List<ProductDto>>
{
    private readonly IAppDbContext _db;
    public GetCategoriesHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<ProductDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _db.Products.Include(x => x.Category).AsNoTracking().Select(p => new ProductDto(p.Id, p.Category.Name, p.Title, p.Price)).ToListAsync();
    }
}