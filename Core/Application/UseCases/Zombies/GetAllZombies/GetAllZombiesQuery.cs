using Application.Base;
using Application.Dtos;
using Domain.Contracts.Persistence;
using MediatR;

namespace Application.UseCases.Zombies.GetAllZombies;

public class GetAllZombiesQuery(IZombieRepository zombieRepository)
    : IRequestHandler<GetAllZombiesRequest, ResponseBase<IReadOnlyList<ZombieDto>>>
{
    public async Task<ResponseBase<IReadOnlyList<ZombieDto>>> Handle(GetAllZombiesRequest request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Domain.Entities.ZombieEntity> zombies = await zombieRepository.GetAllActiveAsync(cancellationToken);
        List<ZombieDto> zombieDtos = zombies.Select(z => new ZombieDto
        {
            Id = z.Id,
            Tipo = z.Tipo,
            TiempoDisparo = z.TiempoDisparo,
            BalasNecesarias = z.BalasNecesarias,
            NivelAmenaza = z.NivelAmenaza
        }).ToList();
        return ResponseBase<IReadOnlyList<ZombieDto>>.Ok(zombieDtos, $"Se encontraron {zombieDtos.Count} zombies activos.");
    }

}
