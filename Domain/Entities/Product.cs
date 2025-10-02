using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Product : BaseEntity<string>
{
    public string? Name { get; set; } = default!;
    public string? Description { get; set; }
    public Money? Price { get; set; }
    public bool IsActive { get; set; }

    public int BrandId { get; set; } 
    public Brand? Brand { get; set; } 
    public int CategoryId { get; set; } 
    public Category? Category { get; set; }
    private Product() { }// EF
}
