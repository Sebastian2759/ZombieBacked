using Domain.Base;

namespace Domain.Entities;

/// Registro de defensa de un usuario en una simulación específica,
/// con los puntos obtenidos durante la misma.
/// </summary>
public class DefenseEntity : EntityBase
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }

    public Guid SimulacionId { get; set; }

    /// <summary>Puntos acumulados durante la defensa. Debe ser mayor a 0.</summary>
    public int PuntosObtenidos { get; set; }

    public DateTime Timestamp { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdateAtUtc { get; set; }

}
