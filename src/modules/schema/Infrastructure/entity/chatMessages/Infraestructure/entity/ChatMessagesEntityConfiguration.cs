using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class ChatMessagesEntityConfiguration : IEntityTypeConfiguration<ChatMessagesEntity>
{
    public void Configure(EntityTypeBuilder<ChatMessagesEntity> builder)
    {
        builder.ToTable("chat_messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.ChatRoomId)
            .HasColumnName("chat_room_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.SenderId)
            .HasColumnName("sender_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.MessageTypeId)
            .HasColumnName("message_type_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.MessageContent)
            .HasColumnName("message_content")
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

        builder.HasOne<ChatRoomsEntity>()
            .WithMany()
            .HasForeignKey(x => x.ChatRoomId)
            .HasConstraintName("fk_cm_room")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.SenderId)
            .HasConstraintName("fk_cm_sender")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<MessageTypeEntity>()
            .WithMany()
            .HasForeignKey(x => x.MessageTypeId)
            .HasConstraintName("fk_cm_msgtype")
            .OnDelete(DeleteBehavior.Restrict);

    }
}