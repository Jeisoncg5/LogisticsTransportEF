using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PaymentProvidersEntityConfiguration : IEntityTypeConfiguration<PaymentProvidersEntity>
{
    public void Configure(EntityTypeBuilder<PaymentProvidersEntity> builder)
    {
        builder.ToTable("payment_providers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(100);

    }
}