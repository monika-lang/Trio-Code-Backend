using System;
using Microsoft.EntityFrameworkCore;
using JyskApi.Application.Interfaces;
using JyskApi.Domain.Entities;

namespace JyskApi.Infrastructure.Persistence;

public class DataContext : DbContext, IAppDbContext
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    public DataContext(DbContextOptions options) :base(options){}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}
