using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class StateOrRegionEntityConfiguration : IEntityTypeConfiguration<StateOrRegionEntity>
{
    public void Configure(EntityTypeBuilder<StateOrRegionEntity> builder)
    {
        builder.ToTable("stateorregion");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(60);

        builder.Property(x => x.CountryId)
            .HasColumnName("country_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<CountriesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CountryId)
            .HasConstraintName("fk_sor_country")
            .OnDelete(DeleteBehavior.Restrict);

    }
}