using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class RatingsEntityConfiguration : IEntityTypeConfiguration<RatingsEntity>
{
    public void Configure(EntityTypeBuilder<RatingsEntity> builder)
    {
        builder.ToTable("ratings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.EvaluatorId)
            .HasColumnName("evaluator_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.EvaluatedId)
            .HasColumnName("evaluated_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Score)
            .HasColumnName("score")
            .HasColumnType("smallint");

        builder.Property(x => x.Comment)
            .HasColumnName("comment")
            .HasColumnType("text");

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.EvaluatorId)
            .HasConstraintName("fk_rat_evaluator")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.EvaluatedId)
            .HasConstraintName("fk_rat_evaluated")
            .OnDelete(DeleteBehavior.Restrict);

    }
}