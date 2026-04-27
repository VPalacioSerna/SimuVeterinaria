using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public class Propietario
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(100)]
  public string Nombre { get; set; } = string.Empty;

  [Required]
  [MaxLength(20)]
  public string Documento { get; set; } = string.Empty;

  [Required]
  [MaxLength(20)]
  public string Telefono { get; set; } = string.Empty;

  [Required]
  [MaxLength(100)]
  public string Email { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  public DateTime? DeletedAt { get; set; }
  
  //navegacion
  public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}