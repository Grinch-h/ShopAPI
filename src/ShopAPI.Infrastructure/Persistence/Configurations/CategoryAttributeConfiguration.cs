using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Attributes.ValueObjects;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class CategoryAttributeConfiguration : IEntityTypeConfiguration<CategoryAttribute>
{
    public void Configure(EntityTypeBuilder<CategoryAttribute> builder)
    {
        builder.ToTable("category_attributes");

        builder.HasKey(x => x.Id)
            .HasName("pk_category_attributes");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.OwnsOne(x => x.Name, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName("name")
                .HasMaxLength(45)
                .IsRequired();

            name.HasIndex(n => n.Value)
                .IsUnique()
                .HasDatabaseName("ux_category_attributes_name");
        });

        builder.Property(x => x.ValueType)
            .HasConversion(
                valueType => valueType.Value,
                value => new AttributeValueType(value))
            .HasColumnName("value_type")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.Unit)
            .HasConversion(
                unit => unit == null ? null : unit.Value,
                value => value == null ? null : new AttributeUnit(value))
            .HasColumnName("unit")
            .HasMaxLength(25)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }
}