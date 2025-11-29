namespace GymApi.Models
{
    public class Membresia
    {
        public int Id { get; set; }

        public int SocioId { get; set; }
        public Socio? Socio { get; set; }

        public required string Tipo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Precio { get; set; }
        public bool Activa { get; set; }
    }
}
