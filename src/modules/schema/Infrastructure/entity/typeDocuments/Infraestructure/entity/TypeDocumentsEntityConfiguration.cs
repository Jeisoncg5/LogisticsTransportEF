using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class TypeDocumentsEntityConfiguration : IEntityTypeConfiguration<TypeDocumentsEntity>
{
    public void Configure(EntityTypeBuilder<TypeDocumentsEntity> builder)
    {
        builder.ToTable("type_documents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(50);

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<DocumentCategoryEntity>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .HasConstraintName("fk_td_category")
            .OnDelete(DeleteBehavior.Restrict);

    }
}