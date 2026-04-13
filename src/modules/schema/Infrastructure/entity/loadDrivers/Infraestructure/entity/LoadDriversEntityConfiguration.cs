using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class LoadDriversEntityConfiguration : IEntityTypeConfiguration<LoadDriversEntity>
{
    public void Configure(EntityTypeBuilder<LoadDriversEntity> builder)
    {
        builder.ToTable("load_drivers");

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

        builder.Property(x => x.AssignDate)
            .HasColumnName("assign_date")
            .HasColumnType("datetime");

        builder.Property(x => x.UnassignDate)
            .HasColumnName("unassign_date")
            .HasColumnType("datetime");

        builder.Property(x => x.ReassignmentReason)
            .HasColumnName("reassignment_reason")
            .HasColumnType("text");

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_ld_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DriversEntity>()
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .HasConstraintName("fk_ld_driver")
            .OnDelete(DeleteBehavior.Restrict);

    }
}