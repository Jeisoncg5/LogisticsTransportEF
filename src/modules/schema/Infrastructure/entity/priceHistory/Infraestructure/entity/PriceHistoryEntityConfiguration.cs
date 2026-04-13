using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PriceHistoryEntityConfiguration : IEntityTypeConfiguration<PriceHistoryEntity>
{
    public void Configure(EntityTypeBuilder<PriceHistoryEntity> builder)
    {
        builder.ToTable("price_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.OriginCityId)
            .HasColumnName("origin_city_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DestinationCityId)
            .HasColumnName("destination_city_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.TypeLoadId)
            .HasColumnName("type_load_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.MinPrice)
            .HasColumnName("min_price")
            .HasPrecision(18, 4);

        builder.Property(x => x.MaxPrice)
            .HasColumnName("max_price")
            .HasPrecision(18, 4);

        builder.Property(x => x.AveragePrice)
            .HasColumnName("average_price")
            .HasPrecision(18, 4);

        builder.Property(x => x.ReferencePrice)
            .HasColumnName("reference_price")
            .HasPrecision(18, 4);

        builder.Property(x => x.ReferenceDate)
            .HasColumnName("reference_date")
            .HasColumnType("date");

        builder.HasOne<CitiesOrMunicipalitiesEntity>()
            .WithMany()
            .HasForeignKey(x => x.OriginCityId)
            .HasConstraintName("fk_ph_origin")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CitiesOrMunicipalitiesEntity>()
            .WithMany()
            .HasForeignKey(x => x.DestinationCityId)
            .HasConstraintName("fk_ph_dest")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TypeLoadEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeLoadId)
            .HasConstraintName("fk_ph_type")
            .OnDelete(DeleteBehavior.Restrict);

    }
}