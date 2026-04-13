using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class LoadImagesEntityConfiguration : IEntityTypeConfiguration<LoadImagesEntity>
{
    public void Configure(EntityTypeBuilder<LoadImagesEntity> builder)
    {
        builder.ToTable("load_images");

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

        builder.Property(x => x.ImageUrl)
            .HasColumnName("image_url")
            .HasColumnType("text");

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(100);

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_li_load")
            .OnDelete(DeleteBehavior.Restrict);

    }
}