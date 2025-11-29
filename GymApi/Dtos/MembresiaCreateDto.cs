namespace GymApi.Dtos
{
    public class MembresiaCreateDto
    {
        public required string DniSocio { get; set; }  // DNI en lugar de ID
        public required string Tipo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Precio { get; set; }
        public bool Activa { get; set; }
    }
}
