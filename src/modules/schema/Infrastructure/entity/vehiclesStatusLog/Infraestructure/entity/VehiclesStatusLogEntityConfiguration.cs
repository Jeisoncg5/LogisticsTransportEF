using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class VehiclesStatusLogEntityConfiguration : IEntityTypeConfiguration<VehiclesStatusLogEntity>
{
    public void Configure(EntityTypeBuilder<VehiclesStatusLogEntity> builder)
    {
        builder.ToTable("vehicles_status_log");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.VehicleId)
            .HasColumnName("vehicle_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.StatusId)
            .HasColumnName("status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.ChangedAt)
            .HasColumnName("changed_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.ChangedBy)
            .HasColumnName("changed_by")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<VehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .HasConstraintName("fk_vsl_vehicle")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VehiclesStatusEntity>()
            .WithMany()
            .HasForeignKey(x => x.StatusId)
            .HasConstraintName("fk_vsl_status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.ChangedBy)
            .HasConstraintName("fk_vsl_person")
            .OnDelete(DeleteBehavior.Restrict);

    }
}