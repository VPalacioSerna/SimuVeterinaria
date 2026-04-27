using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.DTO.VeterinarioDTO;

public class UpdateVeterinarioDTO
{
  public int Id { get; set; }

  [Required(ErrorMessage = "El nombre es requerido")]
  [MaxLength(100, ErrorMessage = "Maximo 100 caracteres")]
  public string Nombre { get; set; } = string.Empty;

  [Required(ErrorMessage = "La especialidad es requerida")]
  [MaxLength(100, ErrorMessage = "Maximo 100 caracteres")]
  public string Especialidad { get; set; } = string.Empty;
}