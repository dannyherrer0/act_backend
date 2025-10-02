using System;

namespace Domain.Entities;

public class Category : BaseEntity<int>
{
    public string? Name { get; set; } = default!;
    public virtual ICollection<Product>? Products { get; set; } = new HashSet<Product>(); // Relacion  1:N
   private Category() { }
}
