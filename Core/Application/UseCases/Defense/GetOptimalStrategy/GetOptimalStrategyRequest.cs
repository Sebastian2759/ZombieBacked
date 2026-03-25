using Application.Base;
using MediatR;

namespace Application.UseCases.Defense.GetOptimalStrategy;

public class GetOptimalStrategyRequest : IRequest<ResponseBase<GetOptimalStrategyResponse>>
{
    public int Bulletes { get; set; }

    public int SecondsAvaliable { get; set; }  
}
