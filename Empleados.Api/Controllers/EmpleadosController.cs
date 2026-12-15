using Empleados.Application.DTOs;
using Empleados.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Empleados.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadosController(IEmpleadoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EmpleadoDto>>> ObtenerTodos() =>
        Ok(await service.ObtenerTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmpleadoDto>> ObtenerPorId(int id)
    {
        var empleado = await service.ObtenerPorIdAsync(id);
        return empleado is null ? NoExiste(id) : Ok(empleado);
    }

    [HttpPost]
    public async Task<ActionResult<EmpleadoDto>> Crear(EmpleadoRequestDto dto)
    {
        var creado = await service.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, EmpleadoRequestDto dto) =>
        await service.ActualizarAsync(id, dto) ? NoContent() : NoExiste(id);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id) =>
        await service.EliminarAsync(id) ? NoContent() : NoExiste(id);

    private NotFoundObjectResult NoExiste(int id) =>
        NotFound(new { mensaje = $"No existe un empleado con Id {id}." });
}