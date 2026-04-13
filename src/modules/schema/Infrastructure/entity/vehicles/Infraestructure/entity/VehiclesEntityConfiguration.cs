using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class VehiclesEntityConfiguration : IEntityTypeConfiguration<VehiclesEntity>
{
    public void Configure(EntityTypeBuilder<VehiclesEntity> builder)
    {
        builder.ToTable("vehicles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.Plate)
            .HasColumnName("plate")
            .HasMaxLength(15);

        builder.Property(x => x.TypeVehicleId)
            .HasColumnName("type_vehicle_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Model)
            .HasColumnName("model")
            .HasMaxLength(50);

        builder.Property(x => x.Brand)
            .HasColumnName("brand")
            .HasMaxLength(50);

        builder.Property(x => x.Color)
            .HasColumnName("color")
            .HasMaxLength(30);

        builder.Property(x => x.Year)
            .HasColumnName("year")
            .HasColumnType("char(4)")
            .HasMaxLength(4);

        builder.Property(x => x.OwnerId)
            .HasColumnName("owner_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.ChassisNumber)
            .HasColumnName("chassis_number")
            .HasMaxLength(50);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.HasOne<TypeVehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeVehicleId)
            .HasConstraintName("fk_veh_type")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.OwnerId)
            .HasConstraintName("fk_veh_owner")
            .OnDelete(DeleteBehavior.Restrict);

    }
}