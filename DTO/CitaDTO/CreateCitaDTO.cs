using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.DTO.CitaDTO;

public class CreateCitaDTO
{
  [Required(ErrorMessage = "Seleccione una mascota")]
  public int Mascota_id { get; set; }

  [Required(ErrorMessage = "Seleccione un veterinario")]
  public int Veterinario_id { get; set; }

  [Required(ErrorMessage = "La fecha y hora de inicio es requerida")]
  public DateTime FechaInicio { get; set; }

  [Required(ErrorMessage = "La fecha y hora de fin es requerida")]
  public DateTime FechaFin { get; set; }
}