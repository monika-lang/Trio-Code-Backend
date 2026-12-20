using System;
using JyskApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JyskApi.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Category> Categories{get;}
    DbSet<Product> Products{get;}
    DbSet<ProductImage> ProductImages{get;}
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
