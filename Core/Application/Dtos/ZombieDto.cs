namespace Application.Dtos;

public class ZombieDto
{
    public Guid Id { get; set; }
    public string? Tipo { get; set; }
    public int TiempoDisparo { get; set; }
    public int BalasNecesarias { get; set; }
    public int NivelAmenaza { get; set; }
}
