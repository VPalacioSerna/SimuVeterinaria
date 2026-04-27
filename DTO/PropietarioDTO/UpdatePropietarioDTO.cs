using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.DTO.PropietarioDTO;

public class UpdatePropietarioDTO
{
  public int Id { get; set; }
  [Required(ErrorMessage = "El nombre es requerido")]
  [MaxLength(100, ErrorMessage = "Maximo 100 caracteres")]
  public string Nombre { get; set; } = string.Empty;
  [Required(ErrorMessage = "El documento es requerido")]
  [MaxLength(20, ErrorMessage = "Maximo 20 caracteres")]
  public string Documento { get; set; } = string.Empty;
  [Required(ErrorMessage = "El telefono es requerido")]
  [MaxLength(20, ErrorMessage = "Maximo 20 caracteres")]
  public string Telefono { get; set; } = string.Empty;
  [Required(ErrorMessage = "El email es requerido")]
  [MaxLength(100, ErrorMessage = "Maximo 100 caracteres")]
  public string Email { get; set; } = string.Empty;
}