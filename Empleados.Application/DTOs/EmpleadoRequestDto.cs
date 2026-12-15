using System.ComponentModel.DataAnnotations;

namespace Empleados.Application.DTOs;

public class EmpleadoRequestDto : IValidatableObject
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe tener exactamente 10 dígitos.")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El puesto es obligatorio.")]
    [StringLength(100, ErrorMessage = "El puesto no puede tener más de 100 caracteres.")]
    public string Puesto { get; set; } = string.Empty;

    public DateTime FechaIngreso { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaIngreso == default)
            yield return new ValidationResult("La fecha de ingreso es obligatoria.", [nameof(FechaIngreso)]);
        else if (FechaIngreso.Date > DateTime.Today)
            yield return new ValidationResult("La fecha de ingreso no puede ser futura.", [nameof(FechaIngreso)]);
    }
}