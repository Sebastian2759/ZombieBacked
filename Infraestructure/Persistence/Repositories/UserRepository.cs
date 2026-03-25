using Domain.Contracts.Persistence;
using Domain.Entities;
using Domain.QueryModels;
using Microsoft.EntityFrameworkCore;
using Persistence.Base;
using Persistence.Context;

namespace Persistence.Repositories;

public sealed class UserRepository(AppDbContext db)
    : RepositoryGeneric<UserEntity>(db), IUserRepository
{

    private readonly AppDbContext _ctx = db;
    public async Task<UserEntity> FindByEmailAsync(string email, CancellationToken ct = default)
    {
        return await DbSet.AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public async Task<UserEntity> FindByUserNameAsync(string nombre, CancellationToken ct = default)
    {
        return await DbSet.AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Nombre == nombre, ct);
    }

    public async Task<IReadOnlyList<DefenseRankingQueryModel>> GetDefenseRankingAsync(int top, CancellationToken ct = default)
    {
        var row = await _ctx.Usuarios
            .AsNoTracking()
            .Where(u => u.IsActive)
            .Join(_ctx.Defenses.AsNoTracking(),
                u => u.Id,
                d => d.UsuarioId,
                (u, d) => new { u, d }).
                GroupBy(x => new { x.u.Id, x.u.Nombre, x.u.Email, x.u.Rol })
                .Select(g => new
                {
                    g.Key.Nombre,
                    g.Key.Email,
                    g.Key.Rol,
                    TotalPuntos = g.Sum(x => x.d.PuntosObtenidos),
                    TotalDefensas = g.Count(),
                })
                .OrderByDescending(x => x.TotalPuntos)
                .Take(top)
                .ToListAsync(ct);

        return row
            .Select((r, idx) => new DefenseRankingQueryModel
            {
                Posicion = idx + 1,
                Nombre = r.Nombre,
                Email = r.Email,
                Rol = r.Rol,
                TotalPuntos = r.TotalPuntos,
                TotalDefensas = r.TotalDefensas
            })
            .ToList();
    }
}
