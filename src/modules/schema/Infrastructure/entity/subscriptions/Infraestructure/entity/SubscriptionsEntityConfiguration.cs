using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class SubscriptionsEntityConfiguration : IEntityTypeConfiguration<SubscriptionsEntity>
{
    public void Configure(EntityTypeBuilder<SubscriptionsEntity> builder)
    {
        builder.ToTable("subscriptions");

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

        builder.Property(x => x.SubscriptionTypeId)
            .HasColumnName("subscription_type_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("datetime");

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("datetime");

        builder.Property(x => x.AutoRenew)
            .HasColumnName("auto_renew")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("0")
            .IsRequired();

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_sub_person")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SubscriptionTypeEntity>()
            .WithMany()
            .HasForeignKey(x => x.SubscriptionTypeId)
            .HasConstraintName("fk_sub_type")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TransportCompaniesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .HasConstraintName("fk_sub_company")
            .OnDelete(DeleteBehavior.Restrict);

    }
}