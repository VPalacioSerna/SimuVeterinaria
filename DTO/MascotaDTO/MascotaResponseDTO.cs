namespace SimuVeterianaria.DTO.MascotaDTO;

public class MascotaResponseDTO
{
  public int Id { get; set; }
  public string Nombre { get; set; } = string.Empty;
  public string Especie { get; set; } = string.Empty;
  public string Raza { get; set; } = string.Empty;
  public int Edad { get; set; }
  public decimal Peso { get; set; }
  public int Propietario_id { get; set; }
  public string NombrePropietario { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; }
}
