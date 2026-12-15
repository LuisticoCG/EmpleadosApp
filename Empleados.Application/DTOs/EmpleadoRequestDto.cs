namespace Empleados.Application.DTOs;

public class EmpleadoRequestDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Puesto { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
}