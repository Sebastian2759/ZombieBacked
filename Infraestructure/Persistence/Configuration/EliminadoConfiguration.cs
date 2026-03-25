using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class EliminadoConfiguration : IEntityTypeConfiguration<EliminadoEntity>
{
    public void Configure(EntityTypeBuilder<EliminadoEntity> b)
    {
        b.ToTable("ELIMINADOS");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        b.Property(x => x.PuntosObtenidos)
            .IsRequired();

        b.Property(x => x.EliminadoEn)
            .IsRequired();

        b.Property(x => x.IsActive)
            .IsRequired();

        b.Property(x => x.CreatedAtUtc)
            .IsRequired();

        b.Property(x => x.UpdateAtUtc)
            .IsRequired();

        // FK → Zombies (NO ACTION)
        b.HasOne(x => x.Zombie)
            .WithMany(x => x.Eliminados)
            .HasForeignKey(x => x.ZombieId)
            .HasConstraintName("FK_Eliminados_Zombies")
            .OnDelete(DeleteBehavior.NoAction);
    }
}
