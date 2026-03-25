namespace Application.Dtos
{
    public class EliminadosDto
    {
        public Guid Id { get; set; }
        public Guid DefenseId { get; set; }

        public Guid ZombieId { get; set; }

        public string? ZombieTipo { get; set; }

        public int PuntosObtenidos { get; set; }

        public DateTime EliminadosEn { get; set; }
    }
}
