using Empleados.Domain.Entities;

namespace Empleados.Application.Interfaces;

public interface IEmpleadoRepository
{
    Task<List<Empleado>> ObtenerTodosAsync();
    Task<Empleado?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Empleado empleado);
    Task ActualizarAsync(Empleado empleado);
    Task EliminarAsync(Empleado empleado);
}