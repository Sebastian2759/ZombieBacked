using Domain.Base;

namespace Domain.Entities;


//sumary
//Bitácora de auditoría para registrar cambios en entidades, con detalles de la acción, fecha, valores anteriores y nuevos.
// <summary>
public class AuditLogEntity : EntityBase
{
    public int Id { get; set; }
    public string? EntidadNombre { get; set; }

    public Guid EntidadId { get; set; }

    public string? TipoAcciones { get; set; }

    public DateTime FechaAccion { get; set; }

    public string? ValoresAnteriores { get; set;  }

    public string? ValoresNuevos { get; set; }
}
