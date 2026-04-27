using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public class Veterinario
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(100)]
  public string Nombre { get; set; } = string.Empty;

  [Required]
  [MaxLength(100)]
  public string Especialidad { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  public DateTime? DeletedAt { get; set; }
  
  //navegacion
  public ICollection<HorarioAtencion> HorarioAtenciones { get; set; } = new List<HorarioAtencion>();
  public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}