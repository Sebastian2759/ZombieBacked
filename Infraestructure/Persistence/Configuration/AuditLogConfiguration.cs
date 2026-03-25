using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLogEntity>
{
    public void Configure(EntityTypeBuilder<AuditLogEntity> b)
    {
        b.ToTable("AuditLog");

        b.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        b.Property(x => x.EntidadNombre)
            .HasMaxLength(100);
        b.Property(x => x.TipoAcciones);
        b.Property(x => x.FechaAccion);
        b.Property(x => x.ValoresAnteriores);
        b.Property(x => x.ValoresNuevos);
        b.Property(x => x.EntidadId);


    }
}
