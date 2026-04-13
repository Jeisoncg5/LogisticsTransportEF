using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class NotificationsEntityConfiguration : IEntityTypeConfiguration<NotificationsEntity>
{
    public void Configure(EntityTypeBuilder<NotificationsEntity> builder)
    {
        builder.ToTable("notifications");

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

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(150);

        builder.Property(x => x.NotificationTypeId)
            .HasColumnName("notification_type_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Message)
            .HasColumnName("message")
            .HasColumnType("text");

        builder.Property(x => x.IsRead)
            .HasColumnName("is_read")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("0")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_notif_person")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<NotificationTypeEntity>()
            .WithMany()
            .HasForeignKey(x => x.NotificationTypeId)
            .HasConstraintName("fk_notif_type")
            .OnDelete(DeleteBehavior.Restrict);

    }
}