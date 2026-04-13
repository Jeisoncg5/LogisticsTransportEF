using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class CityPricingRulesEntityConfiguration : IEntityTypeConfiguration<CityPricingRulesEntity>
{
    public void Configure(EntityTypeBuilder<CityPricingRulesEntity> builder)
    {
        builder.ToTable("city_pricing_rules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.CityId)
            .HasColumnName("city_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.BaseCreditPrice)
            .HasColumnName("base_credit_price")
            .HasPrecision(10, 4);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.HasOne<CitiesOrMunicipalitiesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .HasConstraintName("fk_cpr_city")
            .OnDelete(DeleteBehavior.Restrict);

    }
}