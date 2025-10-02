using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Customer : BaseEntity<string>
{
    public string? FirstName { get; set; } = default!;
    public string? LastName { get; set; } = default!;
    public Email? Email { get; set; }
}
