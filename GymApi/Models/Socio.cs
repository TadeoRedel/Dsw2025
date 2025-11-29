namespace GymApi.Models
{
    public class Socio
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Dni { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public required string TipoMembresia { get; set; }

        public ICollection<Membresia>? Membresias { get; set; }
    }
}
