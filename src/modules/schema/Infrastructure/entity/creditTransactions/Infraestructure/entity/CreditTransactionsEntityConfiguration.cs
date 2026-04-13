using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class CreditTransactionsEntityConfiguration : IEntityTypeConfiguration<CreditTransactionsEntity>
{
    public void Configure(EntityTypeBuilder<CreditTransactionsEntity> builder)
    {
        builder.ToTable("credit_transactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.WalletId)
            .HasColumnName("wallet_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.TransactionTypeId)
            .HasColumnName("transaction_type_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 4);

        builder.Property(x => x.BalanceAfter)
            .HasColumnName("balance_after")
            .HasPrecision(18, 4);

        builder.Property(x => x.ReferenceId)
            .HasColumnName("reference_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<CreditWalletEntity>()
            .WithMany()
            .HasForeignKey(x => x.WalletId)
            .HasConstraintName("fk_ct_wallet")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TransactionTypesEntity>()
            .WithMany()
            .HasForeignKey(x => x.TransactionTypeId)
            .HasConstraintName("fk_ct_type")
            .OnDelete(DeleteBehavior.Restrict);

    }
}