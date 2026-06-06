/*
using ExamenFinalProgra3.Data;
using ExamenFinalProgra3.DTOs;
using ExamenFinalProgra3.Models;
using ExamenFinalProgra3.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamenFinalProgra3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OperacionController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly RabbitMQService _rabbitMQ;

    public OperacionController(
        AppDbContext context,
        RabbitMQService rabbitMQ)
    {
        _context = context;
        _rabbitMQ = rabbitMQ;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        int page = 1,
        int pageSize = 10)
    {
        var totalRegistros = await _context.Operaciones.CountAsync();

        var data = await _context.Operaciones
            .Include(o => o.EntidadA)
            .Include(o => o.EntidadB)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            page,
            pageSize,
            totalRegistros,
            totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)pageSize),
            data
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var operacion = await _context.Operaciones
            .Include(o => o.EntidadA)
            .Include(o => o.EntidadB)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (operacion == null)
            return NotFound();

        return Ok(operacion);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CrearOperacionDto dto)
    {
        var entidadA = await _context.EntidadesA
            .FindAsync(dto.EntidadAId);

        if (entidadA == null)
            return BadRequest("EntidadA no existe");

        var entidadB = await _context.EntidadesB
            .FindAsync(dto.EntidadBId);

        if (entidadB == null)
            return BadRequest("EntidadB no existe");

        var operacion = new Operacion
        {
            EntidadAId = dto.EntidadAId,
            EntidadBId = dto.EntidadBId,

            Fecha = DateTime.SpecifyKind(
                dto.Fecha,
                DateTimeKind.Utc),

            Estado = "Pendiente"
        };

        _context.Operaciones.Add(operacion);

        await _context.SaveChangesAsync();

        return Ok(operacion);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CrearOperacionDto dto)
    {
        var operacion = await _context.Operaciones
            .FindAsync(id);

        if (operacion == null)
            return NotFound();

        operacion.EntidadAId = dto.EntidadAId;
        operacion.EntidadBId = dto.EntidadBId;

        operacion.Fecha = DateTime.SpecifyKind(
            dto.Fecha,
            DateTimeKind.Utc);

        await _context.SaveChangesAsync();

        return Ok(operacion);
    }

    [HttpPut("completar/{id}")]
    public async Task<IActionResult> Completar(int id)
    {
        var operacion = await _context.Operaciones
            .FindAsync(id);

        if (operacion == null)
            return NotFound();

        operacion.Estado = "Completada";

        await _context.SaveChangesAsync();

        return Ok(operacion);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var operacion = await _context.Operaciones
            .FindAsync(id);

        if (operacion == null)
            return NotFound();

        _context.Operaciones.Remove(operacion);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("sync")]
    public async Task<IActionResult> CrearSync(
    CrearOperacionDto dto)
    {
        var operacion = new Operacion
        {
            EntidadAId = dto.EntidadAId,
            EntidadBId = dto.EntidadBId,
            Fecha = DateTime.SpecifyKind(
                dto.Fecha,
                DateTimeKind.Utc),
            Estado = "Pendiente"
        };

        _context.Operaciones.Add(operacion);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Operación creada de forma síncrona",
            operacion
        });
    }

    [HttpPost("async")]
    public async Task<IActionResult> CrearAsync(
    CrearOperacionDto dto)
    {
        var operacion = new Operacion
        {
            EntidadAId = dto.EntidadAId,
            EntidadBId = dto.EntidadBId,
            Fecha = DateTime.SpecifyKind(
                dto.Fecha,
                DateTimeKind.Utc),
            Estado = "Pendiente"
        };

        _context.Operaciones.Add(operacion);

        await _context.SaveChangesAsync();

        _rabbitMQ.EnviarMensaje(
            $"Operacion creada: {operacion.Id}");

        return Ok(new
        {
            mensaje = "Operación enviada a RabbitMQ",
            operacion
        });
    }
}
*/