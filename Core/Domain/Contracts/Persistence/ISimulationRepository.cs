using Domain.Base.Interface;
using Domain.Entities;

namespace Domain.Contracts.Persistence;

public interface    ISimulationRepository : IRepositoryGeneric<SimulationEntity>
{
    Task<IReadOnlyList<SimulationEntity>> GetSimulationsAsync(CancellationToken ct);
}
