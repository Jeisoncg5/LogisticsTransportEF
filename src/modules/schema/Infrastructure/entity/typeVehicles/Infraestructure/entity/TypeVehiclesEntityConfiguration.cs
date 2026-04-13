using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class TypeVehiclesEntityConfiguration : IEntityTypeConfiguration<TypeVehiclesEntity>
{
    public void Configure(EntityTypeBuilder<TypeVehiclesEntity> builder)
    {
        builder.ToTable("type_vehicles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(50);

        builder.Property(x => x.CapacityKg)
            .HasColumnName("capacity_kg")
            .HasPrecision(12, 2);

        builder.Property(x => x.Scales)
            .HasColumnName("scales")
            .HasColumnType("smallint");

        builder.Property(x => x.OrderNum)
            .HasColumnName("order_num")
            .HasPrecision(14, 2);

    }
}