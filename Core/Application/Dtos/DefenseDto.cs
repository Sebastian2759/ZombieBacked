namespace Application.Dtos;

public class DefenseDto
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid SimulacionId { get; set; }
    public int PuntosObtenidos { get; set; }
    public DateTime Timestamp { get;set; }
}
