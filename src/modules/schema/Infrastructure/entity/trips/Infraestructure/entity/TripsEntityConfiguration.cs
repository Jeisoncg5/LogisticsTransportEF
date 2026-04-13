using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class TripsEntityConfiguration : IEntityTypeConfiguration<TripsEntity>
{
    public void Configure(EntityTypeBuilder<TripsEntity> builder)
    {
        builder.ToTable("trips");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.LoadId)
            .HasColumnName("load_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DriverId)
            .HasColumnName("driver_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.ManifestNumber)
            .HasColumnName("manifest_number")
            .HasMaxLength(50);

        builder.Property(x => x.TrackingIssue)
            .HasColumnName("tracking_issue")
            .HasMaxLength(100);

        builder.Property(x => x.StatusId)
            .HasColumnName("status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.Property(x => x.StartTime)
            .HasColumnName("start_time")
            .HasColumnType("datetime");

        builder.Property(x => x.EndTime)
            .HasColumnName("end_time")
            .HasColumnType("datetime");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_trip_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DriversEntity>()
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .HasConstraintName("fk_trip_driver")
            .OnDelete(DeleteBehavior.Restrict);

    }
}