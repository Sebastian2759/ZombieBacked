using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class SimulationConfiguration : IEntityTypeConfiguration<SimulationEntity>
    {
        public void Configure(EntityTypeBuilder<SimulationEntity> b)
        {
            b.ToTable("Simulaciones");
            b.HasKey(x => x.Id);

            b.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            b.Property(x => x.Fecha)
                .IsRequired();

            b.Property(x => x.Ubicacion)
                .IsRequired()
                .HasMaxLength(100);

            b.Property(x => x.TiempoDisponible)
                .IsRequired();

            b.Property(x => x.BalasDisponible)
                .IsRequired();

            b.Property(x => x.IsActive)
                .IsRequired();

            b.Property(x => x.CreatedAtUtc)
                .IsRequired();

            b.Property(x => x.UpdateAtUtc)
                .IsRequired();

            b.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Simulaciones_TiempoDisponible", "[TiempoDisponible] > 0");
                t.HasCheckConstraint("CK_Simulaciones_BalasDisponibles", "[BalasDisponible] > 0");
            });
        }
    }
}
