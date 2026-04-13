using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class CompanyVehiclesEntityConfiguration : IEntityTypeConfiguration<CompanyVehiclesEntity>
{
    public void Configure(EntityTypeBuilder<CompanyVehiclesEntity> builder)
    {
        builder.ToTable("company_vehicles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.VehicleId)
            .HasColumnName("vehicle_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.HasOne<TransportCompaniesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .HasConstraintName("fk_compveh_company")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .HasConstraintName("fk_compveh_vehicle")
            .OnDelete(DeleteBehavior.Restrict);

    }
}