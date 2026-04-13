using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class DriversEntityConfiguration : IEntityTypeConfiguration<DriversEntity>
{
    public void Configure(EntityTypeBuilder<DriversEntity> builder)
    {
        builder.ToTable("drivers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.PersonId)
            .HasColumnName("person_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.ExperienceCategory)
            .HasColumnName("experience_category")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_drv_person")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TypeVehiclesEntity>()
            .WithMany()
            .HasForeignKey(x => x.ExperienceCategory)
            .HasConstraintName("fk_drv_typeveh")
            .OnDelete(DeleteBehavior.Restrict);

    }
}