using Application.Dtos;

namespace Application.UseCases.Defense.GetOptimalStrategy;

public class GetOptimalStrategyResponse
{
    public int TotalScore { get; set; }
    public int UsedBullets { get; set; }
    public int UsedSeconds { get; set; }

    public int RemainingBullets { get; set; }
    public int RemainingSeconds { get; set; }

    public IReadOnlyList<ZombieDto> SelectedZombies { get; set; } = new List<ZombieDto>();

}
