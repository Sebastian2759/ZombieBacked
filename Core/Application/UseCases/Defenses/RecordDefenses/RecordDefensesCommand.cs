using Application.Base;
using Application.Dtos;
using Domain.Contracts.Persistence;
using Domain.Entities;
using MediatR;

namespace Application.UseCases.Defenses.RecordDefenses;

public class RecordDefensesCommand(
    IDefenseRepository defenseRepository,
    IEliminadoRepository eliminadoRepository,
    IUserRepository userRepository,
    ISimulationRepository simulationRepository,
    IZombieRepository zombieRepository,
    TimeProvider timeProvider)
    : IRequestHandler<RecordDefensesRequest, ResponseBase<RecordDefensesResponse>>

{
    public async Task<ResponseBase<RecordDefensesResponse>> Handle(RecordDefensesRequest request, CancellationToken cancellationToken)
    {
        var userExists = await userRepository.ExistsAsync(u => u.Id == request.UsuarioId, cancellationToken);

        if (!userExists)
        {
            return ResponseBase<RecordDefensesResponse>.NotFound("Usuario no encontrado.");
        }

        var simulationExists = await simulationRepository.ExistsAsync(s => s.Id == request.SimulacionId, cancellationToken);

        if (!simulationExists)
        {
            return ResponseBase<RecordDefensesResponse>.NotFound("Simulación no encontrada.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var defense = new DefenseEntity
        {
            UsuarioId = request.UsuarioId,
            SimulacionId = request.SimulacionId,
            PuntosObtenidos = request.PuntosObtenidos,
            Timestamp = now,
            IsActive = true,
            CreatedAtUtc = now,
            UpdateAtUtc = now
        };

        defenseRepository.Add(defense);
        await defenseRepository.CommitAsync(cancellationToken);

        var eliminadosDtos = new List<EliminadosDto>();

        foreach (var zombieId in request.ZombiesEliminados)
        {
            var zombie = await zombieRepository.FindAsync(zombieId, cancellationToken);
            if (zombie is null)
            {
                continue;
            }

            var eliminado = new EliminadoEntity
            {
                DefenzaId =defense.Id,
                ZombieId = zombie.Id,
                PuntosObtenidos = zombie.NivelAmenaza,
                EliminadoEn = now,
                IsActive = true,
                CreatedAtUtc = now,
                UpdateAtUtc = now
            };

            eliminadoRepository.Add(eliminado);

            eliminadosDtos.Add(new EliminadosDto
            {
                Id = eliminado.Id,
                DefenseId = eliminado.DefenzaId,
                ZombieId = eliminado.ZombieId,
                ZombieTipo = zombie.Tipo,
                PuntosObtenidos = eliminado.PuntosObtenidos,
                EliminadosEn = eliminado.EliminadoEn
            });

        }

        if (eliminadosDtos.Count > 0)
        {
            await eliminadoRepository.CommitAsync(cancellationToken);
        }

        var dto = new DefenseDto
        {
            Id = defense.Id,
            UsuarioId = defense.UsuarioId,
            SimulacionId = defense.SimulacionId,
            PuntosObtenidos = defense.PuntosObtenidos,
            Timestamp = defense.Timestamp,
        };

        return ResponseBase<RecordDefensesResponse>.Created(new RecordDefensesResponse(dto, eliminadosDtos),
            $"Defensa registrada exitosamente con {eliminadosDtos.Count} zombies eliminados.");

    }
}
