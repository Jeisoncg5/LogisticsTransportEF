using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PersonPlansEntityConfiguration : IEntityTypeConfiguration<PersonPlansEntity>
{
    public void Configure(EntityTypeBuilder<PersonPlansEntity> builder)
    {
        builder.ToTable("person_plans");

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

        builder.Property(x => x.PlanId)
            .HasColumnName("plan_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.PaymentId)
            .HasColumnName("payment_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Balance)
            .HasColumnName("balance")
            .HasPrecision(12, 4);

        builder.Property(x => x.UnitPriceAtPurchase)
            .HasColumnName("unit_price_at_purchase")
            .HasPrecision(12, 4);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_pp_person")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PlansEntity>()
            .WithMany()
            .HasForeignKey(x => x.PlanId)
            .HasConstraintName("fk_pp_plan")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PaymentsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PaymentId)
            .HasConstraintName("fk_pp_payment")
            .OnDelete(DeleteBehavior.Restrict);

    }
}