/*using ExamenFinalProgra3.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamenFinalProgra3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetResumen()
    {
        var totalOperaciones = await _context.Operaciones
            .CountAsync();

        var pendientes = await _context.Operaciones
            .CountAsync(o => o.Estado == "Pendiente");

        var completadas = await _context.Operaciones
            .CountAsync(o => o.Estado == "Completada");

        return Ok(new
        {
            totalOperaciones,
            pendientes,
            completadas
        });
    }

    [HttpGet("por-estado")]
    public async Task<IActionResult> OperacionesPorEstado()
    {
        var resultado = await _context.Operaciones
            .GroupBy(o => o.Estado)
            .Select(g => new
            {
                Estado = g.Key,
                Total = g.Count()
            })
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpGet("por-entidada")]
    public async Task<IActionResult> OperacionesPorEntidadA()
    {
        var resultado = await _context.Operaciones
            .Include(o => o.EntidadA)
            .GroupBy(o => o.EntidadA!.Nombre)
            .Select(g => new
            {
                EntidadA = g.Key,
                TotalOperaciones = g.Count()
            })
            .ToListAsync();

        return Ok(resultado);
    }
}*/