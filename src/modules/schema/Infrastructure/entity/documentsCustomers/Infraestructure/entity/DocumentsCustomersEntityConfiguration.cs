using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DocumentsCustomersEntityConfiguration : IEntityTypeConfiguration<DocumentsCustomersEntity>
{
    public void Configure(EntityTypeBuilder<DocumentsCustomersEntity> builder)
    {
        builder.ToTable("documents_customers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.CustomerId)
            .HasColumnName("customer_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.TypeDocumentId)
            .HasColumnName("type_document_id")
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

        builder.HasOne<CustomersEntity>()
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .HasConstraintName("fk_dc_customer")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TypeDocumentsEntity>()
            .WithMany()
            .HasForeignKey(x => x.TypeDocumentId)
            .HasConstraintName("fk_dc_type")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DocumentsStatusEntity>()
            .WithMany()
            .HasForeignKey(x => x.DocumentStatusId)
            .HasConstraintName("fk_dc_status")
            .OnDelete(DeleteBehavior.Restrict);

    }
}