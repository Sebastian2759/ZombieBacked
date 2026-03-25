
using Application.Dtos;

namespace Application.UseCases.Defenses.RecordDefenses;

public sealed record class RecordDefensesResponse(DefenseDto Defense, IReadOnlyList<EliminadosDto> Eliminados);
