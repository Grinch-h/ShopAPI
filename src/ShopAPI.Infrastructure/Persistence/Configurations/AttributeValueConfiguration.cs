using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.Attributes;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class AttributeValueConfiguration : IEntityTypeConfiguration<AttributeBaseValue>
{
    public void Configure(EntityTypeBuilder<AttributeBaseValue> builder)
    {
        builder.ToTable("attribute_values");

        builder.HasKey(v => v.Id)
            .HasName("pk_attribute_values");

        builder.Property(v => v.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(v => v.AttributeId)
            .HasColumnName("attribute_id")
            .IsRequired();

        builder.HasDiscriminator<string>("value_kind")
            .HasValue<TextAttributeValue>("Text")
            .HasValue<DecimalAttributeValue>("Decimal")
            .HasValue<BoolAttributeValue>("Bool");

        builder.Property<string>("value_kind")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property<int>("ProductId")
            .HasColumnName("product_id")
            .IsRequired();

        builder.HasIndex(v => v.AttributeId)
            .HasDatabaseName("ix_attribute_values_attribute_id");

        builder
            .HasOne<CategoryAttribute>()
            .WithMany()
            .HasForeignKey(v => v.AttributeId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_attribute_values_attribute");

        builder.HasIndex("ProductId", "AttributeId")
            .IsUnique()
            .HasDatabaseName("ux_attribute_values_product_attribute");
    }
}