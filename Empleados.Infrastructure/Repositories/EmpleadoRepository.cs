using Empleados.Application.Interfaces;
using Empleados.Domain.Entities;
using Empleados.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Empleados.Infrastructure.Repositories;

public class EmpleadoRepository(AppDbContext context) : IEmpleadoRepository
{
    public Task<List<Empleado>> ObtenerTodosAsync() =>
        context.Empleados.AsNoTracking().OrderBy(e => e.Id).ToListAsync();

    public Task<Empleado?> ObtenerPorIdAsync(int id) =>
        context.Empleados.FirstOrDefaultAsync(e => e.Id == id);

    public async Task AgregarAsync(Empleado empleado)
    {
        context.Empleados.Add(empleado);
        await context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Empleado empleado)
    {
        context.Empleados.Update(empleado);
        await context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Empleado empleado)
    {
        context.Empleados.Remove(empleado);
        await context.SaveChangesAsync();
    }
}