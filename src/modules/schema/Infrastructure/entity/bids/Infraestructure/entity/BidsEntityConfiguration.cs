using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class BidsEntityConfiguration : IEntityTypeConfiguration<BidsEntity>
{
    public void Configure(EntityTypeBuilder<BidsEntity> builder)
    {
        builder.ToTable("bids");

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

        builder.Property(x => x.VehicleId)
            .HasColumnName("vehicle_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 4);

        builder.Property(x => x.EtaToPickupMin)
            .HasColumnName("eta_to_pickup_min")
            .HasColumnType("int");

        builder.Property(x => x.StatusDate)
            .HasColumnName("status_date")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_bid_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .HasConstraintName("fk_bid_vehicle")
            .OnDelete(DeleteBehavior.Restrict);

    }
}