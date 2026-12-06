using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_ArellanoValverdeJoel.Models;

public class Vehiculo : IValidatableObject
{
    public static readonly string[] EstadosValidos = { "Disponible", "Reservado", "Mantenimiento" };

    public int Id { get; set; }

    [Required(ErrorMessage = "La placa es obligatoria.")]
    [StringLength(10, ErrorMessage = "La placa admite máximo 10 caracteres.")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(60, ErrorMessage = "La marca admite máximo 60 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(60, ErrorMessage = "El modelo admite máximo 60 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El año es obligatorio.")]
    [Display(Name = "Año")]
    public int? Anio { get; set; }

    [Required(ErrorMessage = "El precio es obligatorio.")]
    public decimal? Precio { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        int anioMaximo = DateTime.Now.Year + 1;

        if (Anio.HasValue && (Anio < 1950 || Anio > anioMaximo))
        {
            yield return new ValidationResult($"El año debe estar entre 1950 y {anioMaximo}.", new[] { nameof(Anio) });
        }

        if (Precio.HasValue && Precio <= 0)
        {
            yield return new ValidationResult("El precio debe ser mayor que cero.", new[] { nameof(Precio) });
        }

        if (!string.IsNullOrWhiteSpace(Estado) && !EstadosValidos.Contains(Estado))
        {
            yield return new ValidationResult("El estado debe ser Disponible, Reservado o Mantenimiento.", new[] { nameof(Estado) });
        }
    }
}
