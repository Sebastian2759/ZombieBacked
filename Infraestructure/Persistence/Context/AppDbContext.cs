using Domain.Entities;
using Domain.QueryModels;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ZombieEntity> Zombies { get; set; }
    public DbSet<UserEntity> Usuarios { get; set; }
    public DbSet<SimulationEntity> Simulaciones { get; set; }
    public DbSet<DefenseEntity> Defenses { get; set; }
    public DbSet<EliminadoEntity> Eliminados { get; set; }
    public DbSet<AuditLogEntity> AuditLog { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dbo");

        // Aplica todas las configuraciones IEntityTypeConfiguration<T> del ensamblado
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Keyless: el SP retorna filas de este tipo, no tiene tabla propia
        modelBuilder.Entity<DefenseRankingQueryModel>().HasNoKey();
    }
}
