using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        //definir clave primaria
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        //Restriccion UNIQUE en la columna Name
        builder.HasIndex(p => p.Name).IsUnique();

        //Definir la propiedad Name con longitud maxima
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasMany(p => p.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId);
    }
}
