using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> b)
        {
            b.ToTable("Usuarios");
            b.HasKey(x => x.Id);

            b.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            b.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            b.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(50);

            b.HasIndex(x => x.Email)
                .IsUnique()
                .HasDatabaseName("UQ_Usuarios_Email");

            b.Property(x => x.Rol)
                .IsRequired()
                .HasMaxLength(50);

            b.Property(x => x.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            b.Property(x => x.IsActive)
                .IsRequired();

            b.Property(x => x.CreatedAtUtc)
                .IsRequired();

            b.Property(x => x.UpdateAtUtc)
                .IsRequired();

            // Check constraint: solo roles válidos
            b.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Usuario_Rol", "[Rol] IN ('Admin', 'Defensor', 'Usuario')");
            });
        }
    }
}
