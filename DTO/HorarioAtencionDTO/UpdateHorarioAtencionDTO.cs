using System.ComponentModel.DataAnnotations;
using SimuVeterianaria.Models;

namespace SimuVeterianaria.DTO.HorarioAtencionDTO;

public class UpdateHorarioAtencionDTO
{
  public int Id { get; set; }

  [Required(ErrorMessage = "Seleccione un veterinario")]
  public int Veterinario_id { get; set; }

  [Required(ErrorMessage = "El dia es requerido")]
  public DiaSemana Dia { get; set; }

  [Required(ErrorMessage = "La hora de inicio es requerida")]
  public TimeOnly HoraInicio { get; set; }

  [Required(ErrorMessage = "La hora de fin es requerida")]
  public TimeOnly HoraFin { get; set; }
}