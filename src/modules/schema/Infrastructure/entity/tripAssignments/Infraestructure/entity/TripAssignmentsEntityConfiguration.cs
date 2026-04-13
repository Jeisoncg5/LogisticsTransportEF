using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class TripAssignmentsEntityConfiguration : IEntityTypeConfiguration<TripAssignmentsEntity>
{
    public void Configure(EntityTypeBuilder<TripAssignmentsEntity> builder)
    {
        builder.ToTable("trip_assignments");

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

        builder.Property(x => x.AssignmentRoleId)
            .HasColumnName("assignment_role_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_ta_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DriversEntity>()
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .HasConstraintName("fk_ta_driver")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AssignmentRoleEntity>()
            .WithMany()
            .HasForeignKey(x => x.AssignmentRoleId)
            .HasConstraintName("fk_ta_role")
            .OnDelete(DeleteBehavior.Restrict);

    }
}