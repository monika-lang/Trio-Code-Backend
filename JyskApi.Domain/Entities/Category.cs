using System;
using JyskApi.Domain.Exceptions;

namespace JyskApi.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid? ParentCategoryId {get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt {get; private set;}
    public DateTime? DeletedAt {get; private set;}

    public Category? ParentCategories {get;set;}
    private readonly List<Category>? _childCategories;
    public IReadOnlyCollection<Category>? ChildCategories => _childCategories?.AsReadOnly(); 
    private readonly List<Product>? _products;
    public IReadOnlyCollection<Product>? Products => _products?.AsReadOnly();
    public Category() { }
    public Category(string name)
    {
        if (string.IsNullOrEmpty(name)) throw new DomainException("Category name is required");
        Name = name;
    }

}
