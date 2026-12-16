using System.ComponentModel.DataAnnotations;
using Empleados.Application.DTOs;
using Xunit;

namespace Empleados.Application.Tests.DTOs;

public class EmpleadoRequestDtoTests
{
    private static List<ValidationResult> Validar(EmpleadoRequestDto dto)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), resultados, validateAllProperties: true);
        return resultados;
    }

    private static EmpleadoRequestDto DtoValido() => new()
    {
        Nombre = "Ana López",
        Telefono = "6691234567",
        Puesto = "Contadora",
        FechaIngreso = new DateTime(2024, 3, 15)
    };

    private static bool TieneErrorEn(List<ValidationResult> resultados, string campo) =>
        resultados.Any(r => r.MemberNames.Contains(campo));

    [Fact]
    public void DtoValido_NoTieneErrores()
    {
        Assert.Empty(Validar(DtoValido()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Nombre_Vacio_EsInvalido(string nombre)
    {
        var dto = DtoValido();
        dto.Nombre = nombre;

        Assert.True(TieneErrorEn(Validar(dto), nameof(EmpleadoRequestDto.Nombre)));
    }

    [Theory]
    [InlineData("123")]
    [InlineData("66912345678")]
    [InlineData("669-123-4567")]
    public void Telefono_SinExactamenteDiezDigitos_EsInvalido(string telefono)
    {
        var dto = DtoValido();
        dto.Telefono = telefono;

        Assert.True(TieneErrorEn(Validar(dto), nameof(EmpleadoRequestDto.Telefono)));
    }

    [Fact]
    public void Puesto_DeMasDe80Caracteres_EsInvalido()
    {
        var dto = DtoValido();
        dto.Puesto = new string('a', 81);

        Assert.True(TieneErrorEn(Validar(dto), nameof(EmpleadoRequestDto.Puesto)));
    }

    [Fact]
    public void FechaIngreso_SinValor_EsInvalida()
    {
        var dto = DtoValido();
        dto.FechaIngreso = default;

        Assert.True(TieneErrorEn(Validar(dto), nameof(EmpleadoRequestDto.FechaIngreso)));
    }

    [Fact]
    public void FechaIngreso_Futura_EsInvalida()
    {
        var dto = DtoValido();
        dto.FechaIngreso = DateTime.Today.AddDays(1);

        var resultados = Validar(dto);

        Assert.Contains(resultados, r => r.ErrorMessage == "La fecha de ingreso no puede ser futura.");
    }
}
