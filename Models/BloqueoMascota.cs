using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public class BloqueoMascota
{
  [Key]
  public int Id { get; set; }

  [Required]
  public DateTime BloqueadoHasta { get; set; }

  [Required]
  [MaxLength(255)]
  public string Motivo { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; }
  
  //navegacion
  public int Mascota_id { get; set; }
  public Mascota Mascotas { get; set; }
}