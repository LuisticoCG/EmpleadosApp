using Empleados.Application.Interfaces;
using Empleados.Domain.Entities;

namespace Empleados.Application.Tests.Fakes;

/// <summary>
/// Repositorio falso que guarda los empleados en una lista.
/// Permite probar el servicio sin depender de SQL Server.
/// </summary>
public class RepositorioEmpleadosEnMemoria : IEmpleadoRepository
{
    private readonly List<Empleado> _empleados = [];
    private int _siguienteId = 1;

    public IReadOnlyList<Empleado> Empleados => _empleados;

    public Task<List<Empleado>> ObtenerTodosAsync() =>
        Task.FromResult(_empleados.OrderBy(e => e.Id).ToList());

    public Task<Empleado?> ObtenerPorIdAsync(int id) =>
        Task.FromResult(_empleados.FirstOrDefault(e => e.Id == id));

    public Task AgregarAsync(Empleado empleado)
    {
        empleado.Id = _siguienteId++;
        _empleados.Add(empleado);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(Empleado empleado) => Task.CompletedTask;

    public Task EliminarAsync(Empleado empleado)
    {
        _empleados.Remove(empleado);
        return Task.CompletedTask;
    }
}
