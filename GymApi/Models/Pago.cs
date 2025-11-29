using System;

namespace GymApi.Models
{
public class Pago
{
    public int Id { get; set; }

    // Guardaremos el Dni del socio en vez del Id
    public required string SocioId { get; set; }  // obligatorio
    public Socio? Socio { get; set; }            // navegación opcional

    public required DateTime Fecha { get; set; }
    public required decimal Monto { get; set; }
    public required string Metodo { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}


}
