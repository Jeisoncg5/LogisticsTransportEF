using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class ConductorDocumentsEntityConfiguration : IEntityTypeConfiguration<ConductorDocumentsEntity>
{
    public void Configure(EntityTypeBuilder<ConductorDocumentsEntity> builder)
    {
        builder.ToTable("conductor_documents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.DriverId)
            .HasColumnName("driver_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DocumentType)
            .HasColumnName("document_type")
            .HasMaxLength(50);

        builder.Property(x => x.FileUrl)
            .HasColumnName("file_url")
            .HasColumnType("text");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<DriversEntity>()
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .HasConstraintName("fk_conddoc_driver")
            .OnDelete(DeleteBehavior.Restrict);

    }
}