using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.DTO.PropietarioDTO;

public class PropietarioResponseDTO
{
  public int Id { get; set; }
  public string Nombre { get; set; } = string.Empty;
  public string Documento { get; set; } = string.Empty;
  public string Telefono { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; }
}