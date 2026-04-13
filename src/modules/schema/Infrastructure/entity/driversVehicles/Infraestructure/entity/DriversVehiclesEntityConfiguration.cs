using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DriversVehiclesEntityConfiguration : IEntityTypeConfiguration<DriversVehiclesEntity>
{
    public void Configure(EntityTypeBuilder<DriversVehiclesEntity> builder)
    {
        builder.ToTable("drivers_vehicles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.DriverId)
            .HasColumnName("driver_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.VehicleId)
            .HasColumnName("vehicle_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.AssignedAt)
            .HasColumnName("assigned_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.IsCurrent)
            .HasColumnName("is_current")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.HasOne<DriversEntity>()
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .HasConstraintName("fk_dv_driver")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .HasConstraintName("fk_dv_vehicle")
            .OnDelete(DeleteBehavior.Restrict);

    }
}