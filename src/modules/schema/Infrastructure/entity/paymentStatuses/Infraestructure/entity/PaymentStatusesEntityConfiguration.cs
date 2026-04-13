using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PaymentStatusesEntityConfiguration : IEntityTypeConfiguration<PaymentStatusesEntity>
{
    public void Configure(EntityTypeBuilder<PaymentStatusesEntity> builder)
    {
        builder.ToTable("payment_statuses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(50);

        builder.Property(x => x.BaseCreditPrice)
            .HasColumnName("base_credit_price")
            .HasPrecision(10, 4);

    }
}