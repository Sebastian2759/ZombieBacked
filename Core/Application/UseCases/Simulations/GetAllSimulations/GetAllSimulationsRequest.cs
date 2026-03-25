using Application.Base;
using Application.Dtos;
using MediatR;

namespace Application.UseCases.Simulations.GetAllSimulations;

public class GetAllSimulationsRequest : IRequest<ResponseBase<IReadOnlyList<SimulationDto>>>
{
}
