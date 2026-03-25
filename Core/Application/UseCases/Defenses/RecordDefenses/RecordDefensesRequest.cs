using Application.Base;
using MediatR;

namespace Application.UseCases.Defenses.RecordDefenses;

public class RecordDefensesRequest : IRequest<ResponseBase<RecordDefensesResponse>>
{
    public Guid UsuarioId { get; set; }
    public Guid SimulacionId { get; set; }
    public int PuntosObtenidos { get; set; }
    public IReadOnlyList<Guid> ZombiesEliminados { get; set; } = new List<Guid>();
}
