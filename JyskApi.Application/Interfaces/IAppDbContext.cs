using System;
using JyskApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JyskApi.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Category> Categories{get;}
    DbSet<Product> Products{get;}
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
