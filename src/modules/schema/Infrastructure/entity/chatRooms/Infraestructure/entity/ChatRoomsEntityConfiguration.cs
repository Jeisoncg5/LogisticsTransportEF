using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class ChatRoomsEntityConfiguration : IEntityTypeConfiguration<ChatRoomsEntity>
{
    public void Configure(EntityTypeBuilder<ChatRoomsEntity> builder)
    {
        builder.ToTable("chat_rooms");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.LoadId)
            .HasColumnName("load_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.LastUid)
            .HasColumnName("last_uid")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.StatusId)
            .HasColumnName("status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<LoadsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LoadId)
            .HasConstraintName("fk_cr_load")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<StatusChatEntity>()
            .WithMany()
            .HasForeignKey(x => x.StatusId)
            .HasConstraintName("fk_cr_status")
            .OnDelete(DeleteBehavior.Restrict);

    }
}