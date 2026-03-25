namespace Application.Dtos
{
    public class SimulationDto
    {
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public int TiempoDisponible { get; set; }
        public int BalasDisponible { get; set; }
    }
}
