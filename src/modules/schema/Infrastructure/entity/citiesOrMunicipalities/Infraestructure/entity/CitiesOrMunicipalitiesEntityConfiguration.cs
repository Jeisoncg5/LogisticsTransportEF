using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class CitiesOrMunicipalitiesEntityConfiguration : IEntityTypeConfiguration<CitiesOrMunicipalitiesEntity>
{
    public void Configure(EntityTypeBuilder<CitiesOrMunicipalitiesEntity> builder)
    {
        builder.ToTable("citiesormunicipalities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.StateRegId)
            .HasColumnName("stateregid")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(30);

        builder.Property(x => x.CoordinatesLat)
            .HasColumnName("coordinates_lat")
            .HasPrecision(10, 7);

        builder.Property(x => x.CoordinatesLng)
            .HasColumnName("coordinates_lng")
            .HasPrecision(10, 7);

        builder.HasOne<StateOrRegionEntity>()
            .WithMany()
            .HasForeignKey(x => x.StateRegId)
            .HasConstraintName("fk_city_state")
            .OnDelete(DeleteBehavior.Restrict);

    }
}