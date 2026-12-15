using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.AttributeValue.ValueObjects;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class DecimalAttributeValueConfiguration : IEntityTypeConfiguration<DecimalAttributeValue>
{
    public void Configure(EntityTypeBuilder<DecimalAttributeValue> builder)
    {
        builder.OwnsOne(d => d.Value, value =>
        {
            value.Property(v => v.Value)
                .HasColumnName("value_decimal")
                .HasColumnType("numeric(18,4)");
        });

        builder.Navigation(d => d.Value).IsRequired(false);
    }
}
