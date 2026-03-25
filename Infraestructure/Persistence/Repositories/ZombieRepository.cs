using Domain.Contracts.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Base;
using Persistence.Context;

namespace Persistence.Repositories;

public sealed class ZombieRepository(AppDbContext db)
    : RepositoryGeneric<ZombieEntity>(db), IZombieRepository
{
    public async Task<IReadOnlyList<ZombieEntity>> GetAllActiveAsync(CancellationToken ct = default)
        => await DbSet.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Tipo).ToListAsync(ct);
}
