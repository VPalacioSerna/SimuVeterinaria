using SimuVeterianaria.Models;

namespace SimuVeterianaria.DTO.HorarioAtencionDTO;

public class HorarioAtencionResponseDTO
{
  public int Id { get; set; }
  public DiaSemana Dia { get; set; }
  public string DiaNombre => Dia.ToString();
  public TimeOnly HoraInicio { get; set; }
  public TimeOnly HoraFin { get; set; }
  public int Veterinario_id { get; set; }
  public string NombreVeterinario { get; set; } = string.Empty;
}