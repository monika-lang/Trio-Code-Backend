using System;
using JyskApi.Application.Interfaces;
using MediatR;
using JyskApi.Domain.Entities;

namespace JyskApi.Application.Features.Products;

public record CreateProductCommand(string title, decimal price, Guid categoryId):IRequest<Guid>;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IAppDbContext _db;
    public CreateProductHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(request.title, request.price, request.categoryId);
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return product.Id;
    }
}