using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DisputesEntityConfiguration : IEntityTypeConfiguration<DisputesEntity>
{
    public void Configure(EntityTypeBuilder<DisputesEntity> builder)
    {
        builder.ToTable("disputes");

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

        builder.Property(x => x.ReasonDisputeId)
            .HasColumnName("reason_dispute_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.DisputeStatusId)
            .HasColumnName("dispute_status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_disp_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ReasonDisputesEntity>()
            .WithMany()
            .HasForeignKey(x => x.ReasonDisputeId)
            .HasConstraintName("fk_disp_reason")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DisputesStatusEntity>()
            .WithMany()
            .HasForeignKey(x => x.DisputeStatusId)
            .HasConstraintName("fk_disp_status")
            .OnDelete(DeleteBehavior.Restrict);

    }
}