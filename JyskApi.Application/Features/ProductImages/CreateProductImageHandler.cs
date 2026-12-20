using System;
using System.Reflection;
using JyskApi.Application.Interfaces;
using JyskApi.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace JyskApi.Application.Features.ProductImages;

public record CreateProductImageCommand(Guid productId, IFormFile image):IRequest<Guid>;

public class CreateProductHandler : IRequestHandler<CreateProductImageCommand, Guid>
{
    private readonly IAppDbContext _db;
    public CreateProductHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<Guid> Handle(CreateProductImageCommand request, CancellationToken cancellationToken)
    {
        var order = await _db.ProductImages.Where(pi => pi.ProductId == request.productId).CountAsync()+1;
        var productImage = new ProductImage(request.productId, request.image.FileName, order);
        _db.ProductImages.Add(productImage);
        await _db.SaveChangesAsync();

        return productImage.Id;
    }
}