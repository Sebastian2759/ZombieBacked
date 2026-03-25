namespace Domain.QueryModels;

public class DefenseRankingQueryModel
{
    public int Posicion { get; set; }
    public string? Nombre { get; set; }

    public string? Email { get;set; }

    public string? Rol { get; set; }
    public int TotalPuntos { get; set; }

    public int TotalDefensas { get; set; }
}
