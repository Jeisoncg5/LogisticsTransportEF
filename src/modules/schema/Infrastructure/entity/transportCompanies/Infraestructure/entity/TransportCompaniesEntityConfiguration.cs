using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

public sealed class TransportCompaniesEntityConfiguration : IEntityTypeConfiguration<TransportCompaniesEntity>
{
    public void Configure(EntityTypeBuilder<TransportCompaniesEntity> builder)
    {
        builder.ToTable("transport_companies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .HasMaxLength(36)
            .HasDefaultValueSql("(UUID())")
            .IsRequired();

        builder.Property(x => x.CompanyName)
            .HasColumnName("company_name")
            .HasMaxLength(150);

        builder.Property(x => x.Nit)
            .HasColumnName("nit")
            .HasMaxLength(50);

        builder.Property(x => x.ContactPhone)
            .HasColumnName("contact_phone")
            .HasMaxLength(20);

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasColumnType("text");

        builder.Property(x => x.CityId)
            .HasColumnName("city_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.Origin)
            .HasColumnName("origin")
            .HasColumnType("text");

        builder.Property(x => x.LegalRepresentative)
            .HasColumnName("legal_representative")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.Property(x => x.StatusId)
            .HasColumnName("status_id")
            .HasColumnType("char(36)")
            .HasMaxLength(36);

        builder.HasOne<CitiesOrMunicipalitiesEntity>()
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .HasConstraintName("fk_tc_city")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CompaniesStatusEntity>()
            .WithMany()
            .HasForeignKey(x => x.StatusId)
            .HasConstraintName("fk_tc_status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PersonsEntity>()
            .WithMany()
            .HasForeignKey(x => x.LegalRepresentative)
            .HasConstraintName("fk_tc_legal")
            .OnDelete(DeleteBehavior.Restrict);

    }
}