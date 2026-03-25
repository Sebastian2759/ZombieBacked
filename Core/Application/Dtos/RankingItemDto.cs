namespace Application.Dtos;

public class RankingItemDto
{
    public int Posicion { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public int TotalPuntos { get; set; }
    public int TotalDefensas { get; set; }
}
