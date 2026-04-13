using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DocumentsVehiclesEntityConfiguration : IEntityTypeConfiguration<DocumentsVehiclesEntity>
{
    public void Configure(EntityTypeBuilder<DocumentsVehiclesEntity> builder)
    {
        builder.ToTable("documents_vehicles");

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

        builder.Property(x => x.DocumentNumber)
            .HasColumnName("document_number")
            .HasMaxLength(50);

        builder.Property(x => x.TypeDocumentId)
            .HasColumnName("type_document_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DocumentStatusId)
            .HasColumnName("document_status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<VehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .HasConstraintName("fk_docveh_veh")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TypeDocumentsEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeDocumentId)
            .HasConstraintName("fk_docveh_type")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DocumentsStatusEntity>()
            .WithMany()
            .HasForeignKey(x => x.DocumentStatusId)
            .HasConstraintName("fk_docveh_status")
            .OnDelete(DeleteBehavior.Restrict);

    }
}