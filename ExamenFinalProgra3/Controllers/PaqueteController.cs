using ExamenFinalProgra3.Data;
using ExamenFinalProgra3.DTOs;
using ExamenFinalProgra3.Models;
using ExamenFinalProgra3.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamenFinalProgra3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaqueteController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly RabbitMQService _rabbitMQ;

    public PaqueteController(AppDbContext context, RabbitMQService rabbitMQ)
    {
        _context = context;
        _rabbitMQ = rabbitMQ;
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 1, int pageSize = 5)
    {
        var query = _context.Paquetes.Include(p => p.Cliente);

        var total = await query.CountAsync();

        var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            data,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(total / (double)pageSize)
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var paquete = await _context.Paquetes
            .Include(p => p.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (paquete == null) return NotFound();

        return Ok(paquete);
    }

    [HttpPost("sync")]
    public async Task<IActionResult> CreateSync(PaqueteCreateDto dto)
    {
        var paquete = new Paquete
        {
            Descripcion = dto.Descripcion,
            Peso = dto.Peso,
            ClienteId = dto.ClienteId,
            FechaCreacion = dto.FechaCreacion,
            Estado = "Pendiente"
        };

        _context.Paquetes.Add(paquete);
        await _context.SaveChangesAsync();

        return Ok(paquete);
    }

    [HttpPost("async")]
    public async Task<IActionResult> CreateAsync(PaqueteCreateDto dto)
    {
        var paquete = new Paquete
        {
            Descripcion = dto.Descripcion,
            Peso = dto.Peso,
            ClienteId = dto.ClienteId,
            FechaCreacion = dto.FechaCreacion,
            Estado = "Pendiente"
        };

        _context.Paquetes.Add(paquete);
        await _context.SaveChangesAsync();

        _rabbitMQ.EnviarMensaje($"Paquete creado: {paquete.Id}");

        return Ok(new
        {
            mensaje = "Enviado a RabbitMQ",
            paquete
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PaqueteCreateDto dto)
    {
        var paquete = await _context.Paquetes.FindAsync(id);
        if (paquete == null) return NotFound();

        paquete.Descripcion = dto.Descripcion;
        paquete.Peso = dto.Peso;
        paquete.ClienteId = dto.ClienteId;
        paquete.FechaCreacion = dto.FechaCreacion;
        paquete.Estado = dto.Estado;

        await _context.SaveChangesAsync();
        return Ok(paquete);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var paquete = await _context.Paquetes.FindAsync(id);
        if (paquete == null) return NotFound();

        _context.Paquetes.Remove(paquete);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("paginado")]
    public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
    {
        var total = await _context.Paquetes.CountAsync();

        var data = await _context.Paquetes
            .Include(p => p.Cliente)
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            total,
            page,
            pageSize,
            data
        });
    }

    [HttpGet("reportes")]
    public async Task<IActionResult> Reportes()
    {
        var total = await _context.Paquetes.CountAsync();
        var pendientes = await _context.Paquetes.CountAsync(p => p.Estado == "Pendiente");
        var transito = await _context.Paquetes.CountAsync(p => p.Estado == "En tránsito");
        var entregados = await _context.Paquetes.CountAsync(p => p.Estado == "Entregado");

        return Ok(new
        {
            total,
            pendientes,
            transito,
            entregados
        });
    }
}