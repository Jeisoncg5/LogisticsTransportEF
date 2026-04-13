using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DocumentRequiredVehicleEntityConfiguration : IEntityTypeConfiguration<DocumentRequiredVehicleEntity>
{
    public void Configure(EntityTypeBuilder<DocumentRequiredVehicleEntity> builder)
    {
        builder.ToTable("document_required_vehicle");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.TypeVehicleId)
            .HasColumnName("type_vehicle_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.TypeDocumentId)
            .HasColumnName("type_document_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.IsRequired)
            .HasColumnName("is_required")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.HasOne<TypeVehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeVehicleId)
            .HasConstraintName("fk_drv_typeveh2")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TypeDocumentsEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeDocumentId)
            .HasConstraintName("fk_drv_typedoc")
            .OnDelete(DeleteBehavior.Restrict);

    }
}