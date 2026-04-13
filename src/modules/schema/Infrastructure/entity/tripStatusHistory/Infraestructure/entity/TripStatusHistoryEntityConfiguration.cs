using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class TripStatusHistoryEntityConfiguration : IEntityTypeConfiguration<TripStatusHistoryEntity>
{
    public void Configure(EntityTypeBuilder<TripStatusHistoryEntity> builder)
    {
        builder.ToTable("trip_status_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.TripId)
            .HasColumnName("trip_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(50);

        builder.Property(x => x.LocationLat)
            .HasColumnName("location_lat")
            .HasPrecision(10, 7);

        builder.Property(x => x.LocationLng)
            .HasColumnName("location_lng")
            .HasPrecision(10, 7);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<TripsEntity>()
            .WithMany()
            .HasForeignKey(x => x.TripId)
            .HasConstraintName("fk_tsh_trip")
            .OnDelete(DeleteBehavior.Restrict);

    }
}