using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class DefenseConfiguration : IEntityTypeConfiguration<DefenseEntity>
{
    public void Configure(EntityTypeBuilder<DefenseEntity> b)
    {
        b.ToTable("Defenses");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        b.Property(x => x.PuntosObtenidos)
            .IsRequired();

        b.Property(x => x.Timestamp)
            .IsRequired();

        b.Property(x => x.IsActive)
            .IsRequired();

        b.Property(x => x.CreatedAtUtc)
            .IsRequired();

        b.Property(x => x.UpdateAtUtc)
            .IsRequired();

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Defenses_PuntosObtenidos", "[PuntosObtenidos] > 0");
        });
    }
}
