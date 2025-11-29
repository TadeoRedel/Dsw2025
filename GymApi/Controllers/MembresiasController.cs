using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Data;
using GymApi.Models;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("api/membresias")]
    public class MembresiasController : ControllerBase
    {
        private readonly GymContext _context;

        public MembresiasController(GymContext context)
        {
            _context = context;
        }

        // Crear membresía pasándole DNI
       [HttpPost("por-dni/{dni}")]
public async Task<IActionResult> CrearPorDni(string dni, [FromBody] Membresia membresia)
{
    var socio = await _context.Socios.FirstOrDefaultAsync(s => s.Dni == dni);

    if (socio == null)
        return BadRequest("Socio no encontrado para ese DNI.");

    membresia.SocioId = socio.Id;
    membresia.Socio = socio;

    if (membresia.FechaInicio == default)
        membresia.FechaInicio = DateTime.Now;

    _context.Membresias.Add(membresia);
    await _context.SaveChangesAsync();

    return Ok(membresia);
}


        // Obtener membresías de un socio por DNI
        [HttpGet("{dni}")]
        public async Task<IActionResult> GetPorDni(string dni)
        {
            var socio = await _context.Socios
                .Include(s => s.Membresias)
                .FirstOrDefaultAsync(s => s.Dni == dni);

            if (socio == null)
                return NotFound(new { error = "Socio no encontrado." });

            return Ok(socio.Membresias);
        }

        // GET: api/membresias/vencidas
        [HttpGet("vencidas")]
        public async Task<IActionResult> GetMembresiasVencidas()
        {
            var hoy = DateTime.Now;
            var vencidas = await _context.Membresias
                .Include(m => m.Socio)
                .Where(m => m.FechaFin < hoy && m.Activa)
                .ToListAsync();

            return Ok(vencidas);
        }

        // Obtener todas las membresías
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var membresias = await _context.Membresias
                .Include(m => m.Socio)
                .ToListAsync();

            return Ok(membresias);
        }
    }
}
