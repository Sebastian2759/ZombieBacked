
using Domain.Entities;

namespace Domain.Contracts.infraestructure;

public interface IDefenseStrategyService
{
    OptimalStrategyResult Compute(IReadOnlyList<ZombieEntity> zombies, int bullets, int secondsAvailable, CancellationToken ct);
}

public sealed record OptimalStrategyResult(
    int TotalScore,
    int UsedBullets,
    int UsedSeconds,
    IReadOnlyList<ZombieEntity> SelectedZombies
);