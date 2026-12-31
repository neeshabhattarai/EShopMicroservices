using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Entity;
using System.Diagnostics;

namespace Ordering.Infastructure.Data.Configurations;

public class ProcessedMessageConfiguraiton : IEntityTypeConfiguration<ProcessedMessage>
{
    public void Configure(EntityTypeBuilder<ProcessedMessage> builder)
    {
        builder.HasIndex(x => x.Id);
                builder.Property(x => x.MessageId)
            .IsRequired();

        builder.HasIndex(x => x.MessageId)
            .IsUnique();
            }
}
