using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class LoadsEntityConfiguration : IEntityTypeConfiguration<LoadsEntity>
{
    public void Configure(EntityTypeBuilder<LoadsEntity> builder)
    {
        builder.ToTable("loads");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.CustomerId)
            .HasColumnName("customer_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.OriginCityId)
            .HasColumnName("origin_city_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DestinationCityId)
            .HasColumnName("destination_city_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.OriginCoordsLat)
            .HasColumnName("origin_coords_lat")
            .HasPrecision(10, 7);

        builder.Property(x => x.OriginCoordsLng)
            .HasColumnName("origin_coords_lng")
            .HasPrecision(10, 7);

        builder.Property(x => x.DestinationCoordsLat)
            .HasColumnName("destination_coords_lat")
            .HasPrecision(10, 7);

        builder.Property(x => x.DestinationCoordsLng)
            .HasColumnName("destination_coords_lng")
            .HasPrecision(10, 7);

        builder.Property(x => x.GrowingAddress)
            .HasColumnName("growing_address")
            .HasColumnType("text");

        builder.Property(x => x.VolumeM3)
            .HasColumnName("volume_m3")
            .HasPrecision(10, 3);

        builder.Property(x => x.WeightKg)
            .HasColumnName("weight_kg")
            .HasPrecision(10, 3);

        builder.Property(x => x.WheatPrice)
            .HasColumnName("wheat_price")
            .HasPrecision(10, 4);

        builder.Property(x => x.TypeLoadId)
            .HasColumnName("type_load_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.StatusId)
            .HasColumnName("status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<CustomersEntity>()
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .HasConstraintName("fk_load_customer")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CitiesOrMunicipalitiesEntity>()
            .WithMany()
            .HasForeignKey(x => x.OriginCityId)
            .HasConstraintName("fk_load_origin")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CitiesOrMunicipalitiesEntity>()
            .WithMany()
            .HasForeignKey(x => x.DestinationCityId)
            .HasConstraintName("fk_load_dest")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TypeLoadEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeLoadId)
            .HasConstraintName("fk_load_type")
            .OnDelete(DeleteBehavior.Restrict);

    }
}