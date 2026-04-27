using System.ComponentModel.DataAnnotations;
using SimuVeterianaria.Models;

namespace SimuVeterianaria.DTO.CitaDTO;

public class UpdateCitaDTO
{
  public int Id { get; set; }

  [Required(ErrorMessage = "El estado es requerido")]
  public EstadoCita Estado { get; set; }

  [Required(ErrorMessage = "La fecha y hora de inicio es requerida")]
  public DateTime FechaInicio { get; set; }

  [Required(ErrorMessage = "La fecha y hora de fin es requerida")]
  public DateTime FechaFin { get; set; }
}