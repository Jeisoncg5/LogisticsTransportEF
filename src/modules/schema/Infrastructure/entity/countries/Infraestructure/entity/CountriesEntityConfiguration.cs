using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class CountriesEntityConfiguration : IEntityTypeConfiguration<CountriesEntity>
{
    public void Configure(EntityTypeBuilder<CountriesEntity> builder)
    {
        builder.ToTable("countries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.IsoCode)
            .HasColumnName("isocode")
            .HasColumnType("char(3)")
            .HasMaxLength(3);

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(30);

        builder.Property(x => x.PhoneCode)
            .HasColumnName("phone_code")
            .HasMaxLength(5);

    }
}