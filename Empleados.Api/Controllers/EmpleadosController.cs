using Empleados.Application.DTOs;
using Empleados.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Empleados.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadosController(IEmpleadoService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<EmpleadoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EmpleadoDto>>> ObtenerTodos() =>
        Ok(await service.ObtenerTodosAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType<EmpleadoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpleadoDto>> ObtenerPorId(int id)
    {
        var empleado = await service.ObtenerPorIdAsync(id);
        return empleado is null ? NoExiste(id) : Ok(empleado);
    }

    [HttpPost]
    [ProducesResponseType<EmpleadoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmpleadoDto>> Crear(EmpleadoRequestDto dto)
    {
        var creado = await service.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, EmpleadoRequestDto dto) =>
        await service.ActualizarAsync(id, dto) ? NoContent() : NoExiste(id);

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id) =>
        await service.EliminarAsync(id) ? NoContent() : NoExiste(id);

    private ObjectResult NoExiste(int id) =>
        Problem(statusCode: StatusCodes.Status404NotFound,
                title: "Empleado no encontrado",
                detail: $"No existe un empleado con Id {id}.");
}