using Domain.Base;

namespace Domain.Entities;

public class ZombieEntity : EntityBase
{
    public Guid Id { get; set; }

    public string Tipo { get; set; } = string.Empty;

    /// <summary>Segundos entre cada disparo. Debe ser mayor a 0.</summary>
    public int TiempoDisparo { get; set; }

    /// <summary>Número de balas necesarias para eliminar al zombie. Debe ser mayor a 0.</summary>
    public int BalasNecesarias { get; set; }

    /// <summary>Nivel de amenaza del zombie. Debe ser mayor a 0.</summary>
    public int NivelAmenaza { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdateAtUtc { get; set; }
    

    // Navigation properties
    public ICollection<EliminadoEntity> Eliminados { get; set; } = new List<EliminadoEntity>();
}
