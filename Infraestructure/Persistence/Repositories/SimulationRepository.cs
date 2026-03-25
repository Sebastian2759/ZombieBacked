using Domain.Contracts.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Base;
using Persistence.Context;

namespace Persistence.Repositories;

public class SimulationRepository(AppDbContext db)
    : RepositoryGeneric<SimulationEntity>(db), ISimulationRepository
{
    public async Task<IReadOnlyList<SimulationEntity>> GetSimulationsAsync(CancellationToken ct)
        => await DbSet.AsNoTracking().Where(s => s.IsActive).OrderByDescending(s => s.Fecha).ToListAsync(ct);
}
