using System;
using JyskApi.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JyskApi.Application.Features.ProductImages;

public record ProductImageDto(Guid Id, string productName, string Url, int Order);
public record GetProductImagesQuery:IRequest<List<ProductImageDto>>;

public class GetProductImagesHandler : IRequestHandler<GetProductImagesQuery, List<ProductImageDto>>
{
    private readonly IAppDbContext _db;
    public GetProductImagesHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<ProductImageDto>> Handle(GetProductImagesQuery request, CancellationToken cancellationToken)
    {
        var productIamgesList = await _db.ProductImages.Include(x=>x.Product).AsNoTracking().Select(pi => new ProductImageDto(pi.Id, pi.Product.Title, pi.Url, pi.Order)).ToListAsync();
        return productIamgesList.OrderBy(x=> x.Order).ToList();
    }
}