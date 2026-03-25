namespace Application.Dtos;
public class DefenseRankingDto
{
    public int Posicion { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public int TotalPuntos { get; set; }
}
