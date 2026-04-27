using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SimuVeterianaria.DTO.MascotaDTO;

public class UpdateMascotaDTO
{
  public int Id { get; set; }
  
  [Required(ErrorMessage = "El nombre es requerido")]
  [MaxLength(100, ErrorMessage = "Maximo 100 caracteres")]
  public string Nombre { get; set; } = string.Empty;

  [Required(ErrorMessage = "La especie es requerida")]
  [MaxLength(50, ErrorMessage = "Maximo 50 caracteres")]
  public string Especie { get; set; } = string.Empty;

  [Required(ErrorMessage = "La raza es requerida")]
  [MaxLength(50, ErrorMessage = "Maximo 50 caracteres")]
  public string Raza { get; set; } = string.Empty;

  [Required(ErrorMessage = "La edad es requerida")]
  [Range(0, 50, ErrorMessage = "El rango de edad es de 0 a 50")]
  public int Edad { get; set; }

  [Required(ErrorMessage = "El peso es requerido")]
  [Range(0.1, 50, ErrorMessage = "El peso debe estar entre 0.1 y 50")]
  [Precision(5, 2)]
  public decimal Peso { get; set; }
  
  [Required(ErrorMessage = "Seleccione un propietario")]
  public int Propietario_id { get; set; }
}