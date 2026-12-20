using System;

namespace JyskApi.Domain.Entities;

public class ProductImage
{
    public Guid Id {get;set;} = Guid.NewGuid();
    public Guid ProductId{get;set;}
    public string Url{get;set;} = string.Empty;
    public int Order{get;set;}
    public DateTime CreatedAt{get;set;} = DateTime.UtcNow;
    
    public Product? Product{get;set;}

    public ProductImage() { }
    public ProductImage(Guid ProductId, string url, int order)
    {
        this.ProductId = ProductId;
        Url = url;
        Order = order;
    }
}
