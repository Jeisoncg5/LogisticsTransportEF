using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class AuthCredentialsEntityConfiguration : IEntityTypeConfiguration<AuthCredentialsEntity>
{
    public void Configure(EntityTypeBuilder<AuthCredentialsEntity> builder)
    {
        builder.ToTable("auth_credentials");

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

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(100);

        builder.Property(x => x.Password)
            .HasColumnName("password")
            .HasMaxLength(255);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.LockUntil)
            .HasColumnName("lock_until")
            .HasColumnType("datetime");

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_ac_person")
            .OnDelete(DeleteBehavior.Restrict);

    }
}