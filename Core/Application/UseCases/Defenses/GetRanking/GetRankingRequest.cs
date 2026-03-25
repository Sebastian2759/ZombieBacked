using Application.Base;
using Application.Dtos;
using MediatR;

namespace Application.UseCases.Defenses.GetRanking
{
    public class GetRankingRequest :  IRequest<ResponseBase<IReadOnlyList<RankingItemDto>>>
    {
        public int Top { get; set; } = 10;
    }
}
