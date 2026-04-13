using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PlansEntityConfiguration : IEntityTypeConfiguration<PlansEntity>
{
    public void Configure(EntityTypeBuilder<PlansEntity> builder)
    {
        builder.ToTable("plans");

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

        builder.Property(x => x.CreditAmount)
            .HasColumnName("credit_amount")
            .HasPrecision(18, 4);

        builder.Property(x => x.Price)
            .HasColumnName("price")
            .HasPrecision(10, 4);

        builder.Property(x => x.IsCurrent)
            .HasColumnName("is_current")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("0")
            .IsRequired();

    }
}