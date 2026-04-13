using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class CreditWalletEntityConfiguration : IEntityTypeConfiguration<CreditWalletEntity>
{
    public void Configure(EntityTypeBuilder<CreditWalletEntity> builder)
    {
        builder.ToTable("credit_wallet");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.PersonId)
            .HasColumnName("person_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Balance)
            .HasColumnName("balance")
            .HasPrecision(18, 4);

        builder.Property(x => x.LastUpdate)
            .HasColumnName("last_update")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_cw_person")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TransportCompaniesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .HasConstraintName("fk_cw_company")
            .OnDelete(DeleteBehavior.Restrict);

    }
}