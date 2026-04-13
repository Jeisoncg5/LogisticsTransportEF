using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class LoadSuggestionsEntityConfiguration : IEntityTypeConfiguration<LoadSuggestionsEntity>
{
    public void Configure(EntityTypeBuilder<LoadSuggestionsEntity> builder)
    {
        builder.ToTable("load_suggestions");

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

        builder.Property(x => x.CurrentLoadId)
            .HasColumnName("current_load_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Suggestion)
            .HasColumnName("suggestion")
            .HasColumnType("text");

        builder.Property(x => x.Score)
            .HasColumnName("score")
            .HasPrecision(5, 2);

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_ls_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.CurrentLoadId)
            .HasConstraintName("fk_ls_current_load")
            .OnDelete(DeleteBehavior.Restrict);

    }
}