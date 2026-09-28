using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id)
            .HasName("pk_products");

        builder.Property(p => p.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.OwnsOne(p => p.Name, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName("name")
                .HasMaxLength(45)
                .IsRequired();

            name.HasIndex(n => n.Value)
                .HasDatabaseName("ix_products_name");
        });

        builder.Property(p => p.MainImage)
            .HasConversion(
                image => image == null ? null : image.Value,
                value => value == null ? null : new Image(value))
            .HasColumnName("main_image_key")
            .HasMaxLength(200)
            .IsRequired(false);

        builder.OwnsOne(p => p.Quantity, quantity =>
        {
            quantity.Property(q => q.Value)
                .HasColumnName("quantity");
        });

        builder.Navigation(p => p.Quantity).IsRequired(false);

        builder.Property(p => p.Description)
            .HasConversion(
                d => d == null ? null : d.Value,
                value => value == null ? null : new ProductDescription(value))
            .HasColumnName("description")
            .HasMaxLength(2000)
            .IsRequired(false);

        builder.Property(p => p.CategoryId)
            .HasColumnName("category_id")
            .IsRequired();

        builder.Property(p => p.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(p => p.RowVersion)
            .IsRowVersion();

        builder.OwnsOne(p => p.Price, price =>
        {
            price.Property(m => m.Value)
                .HasColumnName("price_value")
                .HasColumnType("numeric(18,2)");

            price.Property(m => m.Currency)
                .HasColumnName("price_currency")
                .HasMaxLength(3);
        });

        builder.Navigation(p => p.Price).IsRequired(false);

        builder
            .HasOne<Category>()
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_products_category");

        builder
            .HasMany(p => p.AdditionalImages)
            .WithOne()
            .HasForeignKey("ProductId")
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_product_images_product");

        builder
            .HasMany(p => p.AttributeValues)
            .WithOne()
            .HasForeignKey("ProductId")
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_attribute_values_product");

        builder.HasIndex(p => p.CategoryId)
            .HasDatabaseName("ix_products_category_id");
    }
}