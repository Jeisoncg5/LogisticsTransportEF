using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PersonsEntityConfiguration : IEntityTypeConfiguration<PersonsEntity>
{
    public void Configure(EntityTypeBuilder<PersonsEntity> builder)
    {
        builder.ToTable("persons");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.FirstName)
            .HasColumnName("first_name")
            .HasMaxLength(50);

        builder.Property(x => x.LastName)
            .HasColumnName("last_name")
            .HasMaxLength(50);

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(100);

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(20);

        builder.Property(x => x.CityId)
            .HasColumnName("city_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.IsAvailable)
            .HasColumnName("is_available")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.Property(x => x.PersonStatusId)
            .HasColumnName("person_status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<CitiesOrMunicipalitiesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .HasConstraintName("fk_persons_city")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonStatusEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonStatusId)
            .HasConstraintName("fk_persons_status")
            .OnDelete(DeleteBehavior.Restrict);

    }
}