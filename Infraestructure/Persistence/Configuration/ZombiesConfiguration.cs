using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class ZombieConfiguration : IEntityTypeConfiguration<ZombieEntity>
    {
        public void Configure(EntityTypeBuilder<ZombieEntity> b)
        {
            b.ToTable("Zombies");
            b.HasKey(x => x.Id);

            b.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            b.Property(x => x.Tipo)
                .IsRequired()
                .HasMaxLength(50);

            b.Property(x => x.TiempoDisparo)
                .IsRequired();

            b.Property(x => x.BalasNecesarias)
                .IsRequired();

            b.Property(x => x.NivelAmenaza)
                .IsRequired();

            b.Property(x => x.IsActive)
                .IsRequired();

            b.Property(x => x.CreatedAtUtc)
                .IsRequired();

            b.Property(x => x.UpdateAtUtc)
                .IsRequired();

            // Check constraints (espejo del DDL)
            b.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Zombies_TiempoDisparo", "[TiempoDisparo] > 0");
                t.HasCheckConstraint("CK_Zombies_BalasNecesarias", "[BalasNecesarias] > 0");
                t.HasCheckConstraint("CK_Zombies_NivelAmenaza", "[NivelAmenaza] > 0");
            });
        }
    }
}
