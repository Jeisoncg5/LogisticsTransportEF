using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DriverBidsEntityConfiguration : IEntityTypeConfiguration<DriverBidsEntity>
{
    public void Configure(EntityTypeBuilder<DriverBidsEntity> builder)
    {
        builder.ToTable("driver_bids");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.BidId)
            .HasColumnName("bid_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DriverId)
            .HasColumnName("driver_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<BidsEntity>()
            .WithMany()
            .HasForeignKey(x => x.BidId)
            .HasConstraintName("fk_db_bid")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DriversEntity>()
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .HasConstraintName("fk_db_driver")
            .OnDelete(DeleteBehavior.Restrict);

    }
}