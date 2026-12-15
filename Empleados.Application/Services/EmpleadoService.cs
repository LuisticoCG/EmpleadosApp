using Empleados.Application.DTOs;
using Empleados.Application.Interfaces;
using Empleados.Domain.Entities;

namespace Empleados.Application.Services;

public class EmpleadoService(IEmpleadoRepository repository) : IEmpleadoService
{
    public async Task<List<EmpleadoDto>> ObtenerTodosAsync()
    {
        var empleados = await repository.ObtenerTodosAsync();
        return empleados.Select(ADto).ToList();
    }

    public async Task<EmpleadoDto?> ObtenerPorIdAsync(int id)
    {
        var empleado = await repository.ObtenerPorIdAsync(id);
        return empleado is null ? null : ADto(empleado);
    }

    public async Task<EmpleadoDto> CrearAsync(EmpleadoRequestDto dto)
    {
        var empleado = new Empleado
        {
            Nombre = dto.Nombre.Trim(),
            Telefono = dto.Telefono.Trim(),
            Puesto = dto.Puesto.Trim(),
            FechaIngreso = dto.FechaIngreso
        };
        await repository.AgregarAsync(empleado);
        return ADto(empleado);
    }

    public async Task<bool> ActualizarAsync(int id, EmpleadoRequestDto dto)
    {
        var empleado = await repository.ObtenerPorIdAsync(id);
        if (empleado is null) return false;

        empleado.Nombre = dto.Nombre.Trim();
        empleado.Telefono = dto.Telefono.Trim();
        empleado.Puesto = dto.Puesto.Trim();
        empleado.FechaIngreso = dto.FechaIngreso;
        await repository.ActualizarAsync(empleado);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var empleado = await repository.ObtenerPorIdAsync(id);
        if (empleado is null) return false;

        await repository.EliminarAsync(empleado);
        return true;
    }

    private static EmpleadoDto ADto(Empleado e) =>
        new(e.Id, e.Nombre, e.Telefono, e.Puesto, e.FechaIngreso);
}