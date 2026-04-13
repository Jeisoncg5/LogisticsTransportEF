using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class AuthSessionsEntityConfiguration : IEntityTypeConfiguration<AuthSessionsEntity>
{
    public void Configure(EntityTypeBuilder<AuthSessionsEntity> builder)
    {
        builder.ToTable("auth_sessions");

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

        builder.Property(x => x.Token)
            .HasColumnName("token")
            .HasMaxLength(500);

        builder.Property(x => x.RefreshToken)
            .HasColumnName("refresh_token")
            .HasMaxLength(500);

        builder.Property(x => x.ExpiresAt)
            .HasColumnName("expires_at")
            .HasColumnType("datetime");

        builder.Property(x => x.DeviceInfo)
            .HasColumnName("device_info")
            .HasColumnType("text");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_as_person")
            .OnDelete(DeleteBehavior.Restrict);

    }
}