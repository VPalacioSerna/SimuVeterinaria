using SimuVeterianaria.DTO.HorarioAtencionDTO;

namespace SimuVeterianaria.DTO.VeterinarioDTO;

public class VeterinarioResponseDTO
{
  public int Id { get; set; }
  public string Nombre { get; set; } = string.Empty;
  public string Especialidad { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; }
  public List<HorarioAtencionResponseDTO> Horarios { get; set; } = new();
}