using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Categories.ValueObjects;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");

        builder.HasKey(c => c.Id)
            .HasName("pk_categories");

        builder.Property(c => c.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .HasConversion(
                name => name.Value,
                value => new CategoryName(value))
            .HasColumnName("name")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(c => c.Image)
            .HasConversion(
                image => image == null ? null : image.Value,
                value => value == null ? null : new Image(value))
            .HasColumnName("image_key")
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(c => c.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(c => c.ParentCategoryId)
            .HasColumnName("parent_category_id")
            .IsRequired(false);

        builder.Property(c => c.RowVersion)
            .IsRowVersion();

        builder.Property<List<int>>("_parentPath")
            .HasColumnName("parent_path")
            .HasColumnType("integer[]")
            .IsRequired();

        builder.HasIndex("_parentPath")
            .HasMethod("gin")
            .HasDatabaseName("ix_categories_parent_path");

        builder.HasIndex(c => c.ParentCategoryId)
            .HasDatabaseName("ix_categories_parent_category_id");

        builder
            .HasOne<Category>()
            .WithMany()
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_categories_parent");

        builder
            .HasMany<CategoryAttributeLink>("_attributeLinks")
            .WithOne()
            .HasForeignKey(l => l.CategoryId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_category_attribute_links_category");
    }
}