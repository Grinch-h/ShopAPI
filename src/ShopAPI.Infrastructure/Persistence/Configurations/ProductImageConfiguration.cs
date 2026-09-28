using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("product_images");

        builder.HasKey(i => i.Id)
            .HasName("pk_product_images");

        builder.Property(i => i.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(i => i.Image)
            .HasConversion(
                image => image.Value,
                value => new Image(value))
            .HasColumnName("image_key")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(i => i.Order)
            .HasColumnName("order_number")
            .IsRequired();

        builder.Property<int>("ProductId")
            .HasColumnName("product_id")
            .IsRequired();

        builder.HasIndex("ProductId")
            .HasDatabaseName("ix_product_images_product_id");
    }
}