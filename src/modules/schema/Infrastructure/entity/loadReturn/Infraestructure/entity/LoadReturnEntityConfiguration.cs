using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class LoadReturnEntityConfiguration : IEntityTypeConfiguration<LoadReturnEntity>
{
    public void Configure(EntityTypeBuilder<LoadReturnEntity> builder)
    {
        builder.ToTable("load_return");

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

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_lr_load")
            .OnDelete(DeleteBehavior.Restrict);

    }
}