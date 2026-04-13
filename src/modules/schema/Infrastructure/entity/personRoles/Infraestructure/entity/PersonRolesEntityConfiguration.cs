using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PersonRolesEntityConfiguration : IEntityTypeConfiguration<PersonRolesEntity>
{
    public void Configure(EntityTypeBuilder<PersonRolesEntity> builder)
    {
        builder.ToTable("person_roles");

        builder.HasKey(x => new { x.RoleId, x.PersonId });

        builder.Property(x => x.RoleId)
            .HasColumnName("role_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .IsRequired();

        builder.Property(x => x.PersonId)
            .HasColumnName("person_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .IsRequired();

        builder.HasOne<RolesEntity>()
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .HasConstraintName("fk_pr_role")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_pr_person")
            .OnDelete(DeleteBehavior.Restrict);

    }
}