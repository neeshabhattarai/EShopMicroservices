using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Entity;

namespace Ordering.Infastructure.Data.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        // builder.ToTable("OutboxMessages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).IsRequired();
        builder.Property(x => x.Content).IsRequired();
        builder.Property(x => x.OccurredOn).IsRequired();
        builder.Property(x => x.MessageId).IsRequired();
        builder.HasIndex(x => x.MessageId).IsUnique();
        builder.Property(x => x.Exchange)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.RoutingKey)
            .IsRequired()
            .HasMaxLength(200);
   

    }
}
