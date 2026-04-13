using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DocumentsDriversEntityConfiguration : IEntityTypeConfiguration<DocumentsDriversEntity>
{
    public void Configure(EntityTypeBuilder<DocumentsDriversEntity> builder)
    {
        builder.ToTable("documents_drivers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.TypeDocumentId)
            .HasColumnName("type_document_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DriverId)
            .HasColumnName("driver_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DocumentNumber)
            .HasColumnName("document_number")
            .HasMaxLength(50);

        builder.Property(x => x.FileUrl)
            .HasColumnName("file_url")
            .HasColumnType("text");

        builder.Property(x => x.DocumentStatusId)
            .HasColumnName("document_status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<TypeDocumentsEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeDocumentId)
            .HasConstraintName("fk_dd_type")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DriversEntity>()
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .HasConstraintName("fk_dd_driver")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DocumentsStatusEntity>()
            .WithMany()
            .HasForeignKey(x => x.DocumentStatusId)
            .HasConstraintName("fk_dd_status")
            .OnDelete(DeleteBehavior.Restrict);

    }
}