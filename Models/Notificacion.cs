using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public class Notificacion
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(50)]
  public string Tipo { get; set; } = string.Empty;

  [Required]
  [MaxLength(50)]
  public string Estado { get; set; } = string.Empty;

  public DateTime? EnviadoAt { get; set; }
  
  //navegacion
  public int Cita_id { get; set; }
  public Cita? Cita { get; set; }
}