using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.AttributeValue.ValueObjects;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class TextAttributeValueConfiguration : IEntityTypeConfiguration<TextAttributeValue>
{
    public void Configure(EntityTypeBuilder<TextAttributeValue> builder)
    {
        builder.Property(t => t.Value)
            .HasConversion(
                v => v == null ? null : v.Value,
                v => v == null ? null : new StringValue(v))
            .HasColumnName("value_text")
            .HasMaxLength(50);
    }
}