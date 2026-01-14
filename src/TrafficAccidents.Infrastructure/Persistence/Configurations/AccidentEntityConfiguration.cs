using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrafficAccidents.Infrastructure.Persistence.Entities;

namespace TrafficAccidents.Infrastructure.Persistence.Configurations;

public sealed class AccidentEntityConfiguration : IEntityTypeConfiguration<AccidentEntity>
{
  public void Configure(EntityTypeBuilder<AccidentEntity> builder)
  {
    builder.ToTable("accidents");

    builder.HasKey(x => x.Id);

    builder.Property(x => x.EventDateTime)
        .IsRequired();

    builder.Property(x => x.Department)
        .HasMaxLength(80)
        .IsRequired();

    builder.Property(x => x.City)
        .HasMaxLength(80)
        .IsRequired();

    builder.Property(x => x.AccidentType)
        .IsRequired();

    builder.Property(x => x.VehiclesInvolved)
        .IsRequired();

    builder.Property(x => x.Victims)
        .IsRequired();

    builder.Property(x => x.Description)
        .HasMaxLength(1000);

    // Índices útiles para filtros
    builder.HasIndex(x => x.Department);
    builder.HasIndex(x => x.EventDateTime);
  }
}
