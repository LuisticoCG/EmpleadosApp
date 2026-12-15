using Empleados.Application.DTOs;

namespace Empleados.Application.Interfaces;

public interface IEmpleadoService
{
    Task<List<EmpleadoDto>> ObtenerTodosAsync();
    Task<EmpleadoDto?> ObtenerPorIdAsync(int id);
    Task<EmpleadoDto> CrearAsync(EmpleadoRequestDto dto);
    Task<bool> ActualizarAsync(int id, EmpleadoRequestDto dto);
    Task<bool> EliminarAsync(int id);
}