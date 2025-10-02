using System;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        //definir clave primaria
        builder.HasKey(p => p.Id);

        //Definir la propiedad FirstName con longitud maxima
        builder.Property(p => p.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Email)
            .HasConversion(
                static v => v.Value,
                v => new Email(v))
            .HasColumnName("Email")
            .HasMaxLength(320)
            .IsRequired();
    }
}
