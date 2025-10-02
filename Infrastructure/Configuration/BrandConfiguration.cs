using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brands");

        //definir clave primaria
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedOnAdd();

        //Restriccion UNIQUE en la columna Name
        builder.HasIndex(b => b.Name).IsUnique();

        //Definir la propiedad Name con longitud maxima
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasMany(b => b.Products)
            .WithOne(p => p.Brand)
            .HasForeignKey(p => p.BrandId);
    }

}
