using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class ChatParticipantsEntityConfiguration : IEntityTypeConfiguration<ChatParticipantsEntity>
{
    public void Configure(EntityTypeBuilder<ChatParticipantsEntity> builder)
    {
        builder.ToTable("chat_participants");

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

        builder.Property(x => x.PersonId)
            .HasColumnName("person_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<ChatRoomsEntity>()
            .WithMany()
            .HasForeignKey(x => x.ChatRoomId)
            .HasConstraintName("fk_cp_room")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_cp_person")
            .OnDelete(DeleteBehavior.Restrict);

    }
}