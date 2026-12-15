using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.AttributeValue;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class TextAttributeValueConfiguration : IEntityTypeConfiguration<TextAttributeValue>
{
    public void Configure(EntityTypeBuilder<TextAttributeValue> builder)
    {
        builder.OwnsOne(t => t.Value, value =>
        {
            value.Property(v => v.Value)
                .HasColumnName("value_text")
                .HasMaxLength(50);
        });

        builder.Navigation(t => t.Value).IsRequired(false);
    }
}
