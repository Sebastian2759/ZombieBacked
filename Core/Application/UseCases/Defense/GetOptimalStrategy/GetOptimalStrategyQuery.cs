using Application.Base;
using Application.Dtos;
using Domain.Contracts.infraestructure;
using Domain.Contracts.Persistence;
using Domain.Entities;
using MediatR;

namespace Application.UseCases.Defense.GetOptimalStrategy;

public class GetOptimalStrategyQuery(IZombieRepository zombieRepository,
    IDefenseStrategyService defenseStrategy)
    : IRequestHandler<GetOptimalStrategyRequest, ResponseBase<GetOptimalStrategyResponse>>
{

    public async Task<ResponseBase<GetOptimalStrategyResponse>> Handle(GetOptimalStrategyRequest request, CancellationToken cancellationToken)
    {
        IReadOnlyList<ZombieEntity> zombies = await zombieRepository.GetAllActiveAsync(cancellationToken);

        if (!zombies.Any())
        {
            return ResponseBase<GetOptimalStrategyResponse>.NotFound(
                "No se encontraron zombies activos para calcular la estrategia óptima.");
        }

        OptimalStrategyResult result = defenseStrategy.Compute(zombies, request.Bulletes, request.SecondsAvaliable, cancellationToken);


        GetOptimalStrategyResponse response = new ()
        {
            TotalScore = result.TotalScore,
            UsedBullets = result.UsedBullets,
            UsedSeconds = result.UsedSeconds,
            RemainingBullets = request.Bulletes - result.UsedBullets,
            RemainingSeconds = request.SecondsAvaliable - result.UsedSeconds,
            SelectedZombies = result.SelectedZombies
            .Select(z => new ZombieDto
            {
                Id = z.Id,
                Tipo = z.Tipo,
                TiempoDisparo = z.TiempoDisparo,
                BalasNecesarias = z.BalasNecesarias,
                NivelAmenaza = z.NivelAmenaza
            }).ToList()
        };
        return ResponseBase<GetOptimalStrategyResponse>.Ok(response,
            $"Estrategia óptima calculada con éxito. Total de zombies seleccionados: {response.SelectedZombies.Count}. Puntaje total: {response.TotalScore}.");
    }
}
