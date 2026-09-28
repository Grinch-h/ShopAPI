using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopAPI.Domain.AttributeValue;

namespace ShopAPI.Infrastructure.Persistence.Configurations;

public class BoolAttributeValueConfiguration : IEntityTypeConfiguration<BoolAttributeValue>
{
    public void Configure(EntityTypeBuilder<BoolAttributeValue> builder)
    {
        builder.Property(b => b.Value)
            .HasColumnName("value_bool");
    }
}