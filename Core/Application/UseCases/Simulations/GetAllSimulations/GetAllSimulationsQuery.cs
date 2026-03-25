using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Base;
using Application.Dtos;
using Domain.Contracts.Persistence;
using MediatR;

namespace Application.UseCases.Simulations.GetAllSimulations;

public class GetAllSimulationsQuery : IRequestHandler<GetAllSimulationsRequest, ResponseBase<IReadOnlyList<SimulationDto>>>
{
    private readonly ISimulationRepository _simulationRepository;

    public GetAllSimulationsQuery(ISimulationRepository simulationRepository)
    {
        _simulationRepository = simulationRepository;
    }

    public async Task<ResponseBase<IReadOnlyList<SimulationDto>>> Handle(GetAllSimulationsRequest request, CancellationToken cancellationToken)
    {
        var entities = await _simulationRepository.GetSimulationsAsync(cancellationToken);
        var simulationDtos = entities.Select(e => new SimulationDto
        {
            Id = e.Id,
            Fecha = e.Fecha,
            Ubicacion = e.Ubicacion,
            TiempoDisponible = e.TiempoDisponible,
            BalasDisponible = e.BalasDisponible
        }).ToList();

        return ResponseBase<IReadOnlyList<SimulationDto>>.Ok(simulationDtos, "Simulaciones obtenidas con éxito.");
    }
}
