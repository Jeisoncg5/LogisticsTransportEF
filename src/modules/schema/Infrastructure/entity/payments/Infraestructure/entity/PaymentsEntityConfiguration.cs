using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PaymentsEntityConfiguration : IEntityTypeConfiguration<PaymentsEntity>
{
    public void Configure(EntityTypeBuilder<PaymentsEntity> builder)
    {
        builder.ToTable("payments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.LoadId)
            .HasColumnName("load_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.PaymentTypeId)
            .HasColumnName("payment_type_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.PaymentProviderId)
            .HasColumnName("payment_provider_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.StatusId)
            .HasColumnName("status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Subtotal)
            .HasColumnName("subtotal")
            .HasPrecision(18, 4);

        builder.Property(x => x.Tax)
            .HasColumnName("tax")
            .HasPrecision(18, 4);

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasPrecision(18, 4);

        builder.Property(x => x.AmountMoney)
            .HasColumnName("amount_money")
            .HasPrecision(18, 4);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_pay_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PaymentProvidersEntity>()
            .WithMany()
            .HasForeignKey(x => x.PaymentProviderId)
            .HasConstraintName("fk_pay_provider")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PaymentStatusesEntity>()
            .WithMany()
            .HasForeignKey(x => x.StatusId)
            .HasConstraintName("fk_pay_status")
            .OnDelete(DeleteBehavior.Restrict);

    }
}