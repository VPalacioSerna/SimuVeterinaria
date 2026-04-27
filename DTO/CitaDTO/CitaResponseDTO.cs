namespace SimuVeterianaria.DTO.CitaDTO;

public class CitaResponseDTO
{
  public int Id { get; set; }
  public DateTime FechaInicio { get; set; }
  public DateTime FechaFin { get; set; }
  public string Estado { get; set; } = string.Empty;

  public int Mascota_id { get; set; }
  public string NombreMascota { get; set; } = string.Empty;

  public int Veterinario_id { get; set; }
  public string NombreVeterinario { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; }
}