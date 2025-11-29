using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Data;
using GymApi.Models;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SociosController : ControllerBase
    {
        private readonly GymContext _context;
        public SociosController(GymContext context) => _context = context;

        // Listar todos los socios
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Socios.ToListAsync());

        // Obtener un socio por DNI
        [HttpGet("{dni}")]
        public async Task<IActionResult> Get(string dni)
        {
            var socio = await _context.Socios.FirstOrDefaultAsync(s => s.Dni == dni);
            if (socio == null) return NotFound("Socio no encontrado");
            return Ok(socio);
        }

        // Crear socio
        [HttpPost]
        public async Task<IActionResult> Create(Socio socio)
        {
            // Validar que no exista otro socio con el mismo DNI
            var existe = await _context.Socios.AnyAsync(s => s.Dni == socio.Dni);
            if (existe)
                return BadRequest("Ya existe un socio con ese DNI.");

            _context.Socios.Add(socio);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { dni = socio.Dni }, socio);
        }

        // Actualizar socio por DNI
       [HttpPut("{dni}")]
public async Task<IActionResult> Update(string dni, Socio socio)
{
    // Buscar el socio existente por DNI
    var socioExistente = await _context.Socios.FirstOrDefaultAsync(s => s.Dni == dni);
    if (socioExistente == null)
        return NotFound("Socio no encontrado");

    // Actualizar solo los campos permitidos
    socioExistente.Nombre = socio.Nombre;
    socioExistente.Telefono = socio.Telefono;
    socioExistente.Direccion = socio.Direccion;

    // Guardar cambios
    await _context.SaveChangesAsync();

    return NoContent();
}


        // Eliminar socio por DNI

        [HttpDelete("{dni}")]
public async Task<IActionResult> DeleteSocio(string dni)
{
    var socio = await _context.Socios
        .Include(s => s.Membresias)
        .FirstOrDefaultAsync(s => s.Dni == dni);

    if (socio == null)
        return NotFound("Socio no encontrado");

    // Si tiene membresías → eliminarlas primero
    if (socio.Membresias.Any())
        _context.Membresias.RemoveRange(socio.Membresias);

    _context.Socios.Remove(socio);
    await _context.SaveChangesAsync();

    return NoContent();
}


    }
}

