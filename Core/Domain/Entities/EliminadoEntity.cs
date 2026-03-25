using Domain.Base;

namespace Domain.Entities;

/// <summary>
/// Registro de un zombie eliminado durante una defensa, con los puntos
/// obtenidos por su eliminación.
/// </summary>
public class EliminadoEntity : EntityBase
{
    public Guid Id { get; set; }

    public Guid DefenzaId { get; set; }

    public Guid ZombieId { get; set; }

    /// <summary>Puntos obtenidos al eliminar el zombie.</summary>
    public int PuntosObtenidos { get; set; }

    public DateTime EliminadoEn { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdateAtUtc { get; set; }

    // Navigation properties
    public DefenseEntity Defense { get; set; } = null!;
    public ZombieEntity Zombie { get; set; } = null!;
}
