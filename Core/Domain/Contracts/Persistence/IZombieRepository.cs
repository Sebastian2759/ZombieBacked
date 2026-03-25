using Domain.Base.Interface;
using Domain.Entities;

namespace Domain.Contracts.Persistence;

public interface IZombieRepository : IRepositoryGeneric<ZombieEntity>
{
    Task<IReadOnlyList<ZombieEntity>> GetAllActiveAsync(CancellationToken ct = default);
}
