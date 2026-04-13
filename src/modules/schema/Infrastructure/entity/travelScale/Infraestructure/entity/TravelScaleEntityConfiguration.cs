using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class TravelScaleEntityConfiguration : IEntityTypeConfiguration<TravelScaleEntity>
{
    public void Configure(EntityTypeBuilder<TravelScaleEntity> builder)
    {
        builder.ToTable("travel_scale");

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
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.OrderNum)
            .HasColumnName("order_num")
            .HasColumnType("smallint");

        builder.Property(x => x.ArrivalEstimated)
            .HasColumnName("arrival_estimated")
            .HasColumnType("datetime");

        builder.Property(x => x.ArrivalActual)
            .HasColumnName("arrival_actual")
            .HasColumnType("datetime");

        builder.HasOne<TripsEntity>()
            .WithMany()
            .HasForeignKey(x => x.TripId)
            .HasConstraintName("fk_ts_trip")
            .OnDelete(DeleteBehavior.Restrict);

    }
}