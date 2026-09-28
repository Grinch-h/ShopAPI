using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Categories;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class CategoryAttributeLinkConfiguration : IEntityTypeConfiguration<CategoryAttributeLink>
{
    public void Configure(EntityTypeBuilder<CategoryAttributeLink> builder)
    {
        builder.ToTable("category_attribute_links");

        builder.HasKey(l => new { l.CategoryId, l.AttributeId })
            .HasName("pk_category_attribute_links");

        builder.Property(l => l.CategoryId)
            .HasColumnName("category_id")
            .IsRequired();

        builder.Property(l => l.AttributeId)
            .HasColumnName("attribute_id")
            .IsRequired();

        builder.HasIndex(l => l.AttributeId)
            .HasDatabaseName("ix_category_attribute_links_attribute_id");

        builder
            .HasOne<CategoryAttribute>()
            .WithMany()
            .HasForeignKey(l => l.AttributeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_category_attribute_links_attribute");
    }
}