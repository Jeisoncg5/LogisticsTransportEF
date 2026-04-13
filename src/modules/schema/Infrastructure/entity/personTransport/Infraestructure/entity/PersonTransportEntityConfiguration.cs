using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class PersonTransportEntityConfiguration : IEntityTypeConfiguration<PersonTransportEntity>
{
    public void Configure(EntityTypeBuilder<PersonTransportEntity> builder)
    {
        builder.ToTable("person_transport");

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

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.RelationTypeId)
            .HasColumnName("relation_type_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnType("tinyint(1)")
            .HasDefaultValueSql("1")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .HasConstraintName("fk_pt_person")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<TransportCompaniesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .HasConstraintName("fk_pt_company")
            .OnDelete(DeleteBehavior.Restrict);

    }
}