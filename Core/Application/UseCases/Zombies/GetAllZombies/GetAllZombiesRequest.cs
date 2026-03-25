using Application.Base;
using Application.Dtos;
using MediatR;

namespace Application.UseCases.Zombies.GetAllZombies;

public class GetAllZombiesRequest : IRequest<ResponseBase<IReadOnlyList<ZombieDto>>>
{
}
