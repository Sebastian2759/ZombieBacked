using Application.Base;
using Application.Dtos;
using Domain.Contracts.Persistence;
using Domain.QueryModels;
using MediatR;

namespace Application.UseCases.Defenses.GetRanking;

public sealed class GetRankingQuery(IUserRepository userRepository)
    : IRequestHandler<GetRankingRequest, ResponseBase<IReadOnlyList<RankingItemDto>>>
{
    public async Task<ResponseBase<IReadOnlyList<RankingItemDto>>> Handle(GetRankingRequest request, CancellationToken cancellationToken)
    {
        IReadOnlyList<DefenseRankingQueryModel> rankingData = await userRepository.GetDefenseRankingAsync(request.Top, cancellationToken);
       
        int top = Math.Clamp(request.Top, 1, 100);
        
        var rankingModels = await userRepository.GetDefenseRankingAsync(top, cancellationToken);

        var items = rankingModels.Select(r => new RankingItemDto
        {
            Posicion = r.Posicion,
            Nombre = r.Nombre ?? "N/A",
            Email = r.Email ?? "N/A",
            Rol = r.Rol ?? "N/A",
            TotalPuntos = r.TotalPuntos
        }).ToList();

        return ResponseBase<IReadOnlyList<RankingItemDto>>.Ok(items, $"Top {top} del ranking de defensa obtenido con éxito.");

       
    }
}
