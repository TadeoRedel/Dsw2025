using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Data;
using GymApi.Models;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly GymContext _context;

        public PagosController(GymContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPagos()
        {
            var pagos = await _context.Pagos.Include(p => p.Socio).ToListAsync();
            return Ok(pagos);
        }

       [HttpPost]
public async Task<IActionResult> CrearPago([FromBody] Pago pago)
{
    if (string.IsNullOrEmpty(pago.SocioId) || string.IsNullOrEmpty(pago.Metodo) || pago.Monto <= 0)
        return BadRequest("Faltan datos obligatorios o monto inválido.");

    var socio = await _context.Socios.FirstOrDefaultAsync(s => s.Dni == pago.SocioId);
    if (socio == null)
        return BadRequest("Socio no encontrado");

    pago.Socio = socio;

    _context.Pagos.Add(pago);
    await _context.SaveChangesAsync();
    return Ok(pago);
}

    }
}

