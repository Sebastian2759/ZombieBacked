using Domain.Base;

namespace Domain.Entities;

public class UserEntity : EntityBase
{
    public Guid Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    /// <summary>Valores permitidos: Admin | Defensor | Usuario</summary>
    public string Rol { get; set; } = string.Empty;

    /// <summary>Hash BCrypt (cost=12) de la contraseña del usuario.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdateAtUtc { get; set; }

    // Navigation properties
    public ICollection<DefenseEntity> Defenses { get; set; } = new List<DefenseEntity>();
}
