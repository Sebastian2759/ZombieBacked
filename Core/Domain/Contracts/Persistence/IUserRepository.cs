

using Domain.Base.Interface;
using Domain.Entities;
using Domain.QueryModels;

namespace Domain.Contracts.Persistence;

public interface IUserRepository : IRepositoryGeneric<UserEntity>
{
    Task<UserEntity> FindByUserNameAsync(string nombre, CancellationToken ct = default);
    Task<UserEntity> FindByEmailAsync(string email, CancellationToken ct = default);
    Task<IReadOnlyList<DefenseRankingQueryModel>> GetDefenseRankingAsync(int top ,CancellationToken ct = default);
}
