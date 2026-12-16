using Empleados.Application.DTOs;
using Empleados.Application.Services;
using Empleados.Application.Tests.Fakes;
using Xunit;

namespace Empleados.Application.Tests.Services;

public class EmpleadoServiceTests
{
    private readonly RepositorioEmpleadosEnMemoria _repositorio = new();
    private readonly EmpleadoService _servicio;

    public EmpleadoServiceTests()
    {
        _servicio = new EmpleadoService(_repositorio);
    }

    private static EmpleadoRequestDto CrearDto(
        string nombre = "Ana López",
        string telefono = "6691234567",
        string puesto = "Contadora") => new()
    {
        Nombre = nombre,
        Telefono = telefono,
        Puesto = puesto,
        FechaIngreso = new DateTime(2024, 3, 15)
    };

    [Fact]
    public async Task CrearAsync_GuardaElEmpleadoYDevuelveSuId()
    {
        var creado = await _servicio.CrearAsync(CrearDto());

        Assert.Equal(1, creado.Id);
        Assert.Equal("Ana López", creado.Nombre);
        Assert.Single(_repositorio.Empleados);
    }

    [Fact]
    public async Task CrearAsync_QuitaEspaciosAlInicioYAlFinal()
    {
        var creado = await _servicio.CrearAsync(CrearDto(nombre: "  Ana López  ", puesto: " Contadora "));

        Assert.Equal("Ana López", creado.Nombre);
        Assert.Equal("Contadora", creado.Puesto);
    }

    [Fact]
    public async Task ObtenerTodosAsync_DevuelveTodosLosEmpleados()
    {
        await _servicio.CrearAsync(CrearDto(nombre: "Ana López"));
        await _servicio.CrearAsync(CrearDto(nombre: "Carlos Ramírez"));

        var empleados = await _servicio.ObtenerTodosAsync();

        Assert.Equal(2, empleados.Count);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_IdInexistente_DevuelveNull()
    {
        var empleado = await _servicio.ObtenerPorIdAsync(999);

        Assert.Null(empleado);
    }

    [Fact]
    public async Task ActualizarAsync_EmpleadoExistente_CambiaSusDatos()
    {
        var creado = await _servicio.CrearAsync(CrearDto());

        var actualizado = await _servicio.ActualizarAsync(creado.Id, CrearDto(puesto: "Gerente de finanzas"));
        var empleado = await _servicio.ObtenerPorIdAsync(creado.Id);

        Assert.True(actualizado);
        Assert.Equal("Gerente de finanzas", empleado!.Puesto);
    }

    [Fact]
    public async Task ActualizarAsync_IdInexistente_DevuelveFalse()
    {
        var actualizado = await _servicio.ActualizarAsync(999, CrearDto());

        Assert.False(actualizado);
    }

    [Fact]
    public async Task EliminarAsync_EmpleadoExistente_LoQuita()
    {
        var creado = await _servicio.CrearAsync(CrearDto());

        var eliminado = await _servicio.EliminarAsync(creado.Id);

        Assert.True(eliminado);
        Assert.Empty(_repositorio.Empleados);
    }

    [Fact]
    public async Task EliminarAsync_IdInexistente_DevuelveFalse()
    {
        var eliminado = await _servicio.EliminarAsync(999);

        Assert.False(eliminado);
    }
}
