using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.AttributeValue.ValueObjects;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class DecimalAttributeValueConfiguration : IEntityTypeConfiguration<DecimalAttributeValue>
{
    public void Configure(EntityTypeBuilder<DecimalAttributeValue> builder)
    {
        builder.Property(d => d.Value)
            .HasConversion(
                v => v == null ? (decimal?)null : v.Value,
                v => v == null ? null : new DecimalValue(v.Value))
            .HasColumnName("value_decimal")
            .HasColumnType("numeric(18,4)");
    }
}