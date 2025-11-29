using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Data;
using GymApi.Models;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private readonly GymContext _context;

        public ReportesController(GymContext context)
        {
            _context = context;
        }

        // Obtener pagos de un socio por DNI
        [HttpGet("PagosPorSocio/{Dni}")]
        public async Task<IActionResult> GetPagosPorSocio(string dni)
        {
            var socio = await _context.Socios.FirstOrDefaultAsync(s => s.Dni == dni);
            if (socio == null)
                return NotFound("Socio no encontrado");

            var pagos = await _context.Pagos
                .Where(p => p.SocioId == dni)
                .ToListAsync();

            return Ok(pagos);
        }

        // =========================
        // NUEVO: Membresías vencidas
        // =========================
        [HttpGet("MembresiasVencidas")]
        public async Task<IActionResult> GetMembresiasVencidas()
        {
            var hoy = DateTime.Now;

            var vencidas = await _context.Membresias
                .Include(m => m.Socio)  // incluir datos del socio
                .Where(m => m.FechaFin < hoy && m.Activa) // vencidas y activas
                .ToListAsync();

            // Solo devolver información relevante
            var resultado = vencidas.Select(m => new
            {
                SocioNombre = m.Socio.Nombre,
                SocioDni = m.Socio.Dni,
                Tipo = m.Tipo,
                FechaFin = m.FechaFin,
                Precio = m.Precio
            });

            return Ok(resultado);
        }
        // GET api/reportes/ganancias?anio=2025&mes=11
[HttpGet("ganancias")]
public async Task<IActionResult> GetGanancias([FromQuery] int? anio, [FromQuery] int? mes)
{
    var pagosQuery = _context.Pagos.AsQueryable();

    // Filtrar por año si se pasa
    if (anio.HasValue)
        pagosQuery = pagosQuery.Where(p => p.Fecha.Year == anio.Value);

    // Filtrar por mes si se pasa
    if (mes.HasValue)
        pagosQuery = pagosQuery.Where(p => p.Fecha.Month == mes.Value);

    // Sumar los montos
    var total = await pagosQuery.SumAsync(p => p.Monto);

    // También podemos devolver cantidad de pagos
    var cantidad = await pagosQuery.CountAsync();

    return Ok(new
    {
        TotalPagos = total,
        CantidadPagos = cantidad,
        Año = anio,
        Mes = mes
    });
}

    }
}
