namespace Empleados.Application.DTOs;

public record EmpleadoDto(int Id, string Nombre, string Telefono, string Puesto, DateTime FechaIngreso);