using Domain.Base;

namespace Domain.Entities;

public class SimulationEntity : EntityBase
{
    public Guid Id { get; set; }

    public DateTime Fecha { get; set; }

    public string Ubicacion { get; set; } = string.Empty;

    /// <summary>Tiempo disponible en segundos. Debe ser mayor a 0.</summary>
    public int TiempoDisponible { get; set; }

    /// <summary>Cantidad de balas disponibles para la simulación. Debe ser mayor a 0.</summary>
    public int BalasDisponible { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdateAtUtc { get; set; }
}
