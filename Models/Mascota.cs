using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SimuVeterianaria.Models;

public class Mascota
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(100)]
  public string Nombre { get; set; } = string.Empty;

  [Required]
  [MaxLength(50)]
  public string Especie { get; set; } = string.Empty;

  [Required]
  [MaxLength(50)]
  public string Raza { get; set; } = string.Empty;

  [MaxLength(25)]
  public int Edad { get; set; }

  [Precision(4, 2)]
  public decimal Peso { get; set; }

  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  public DateTime? DeletedAt { get; set; }
  
  //navegacion
  public int Propietario_id { get; set; }
  public Propietario Propietarios { get; set; }
  
  public ICollection<Cita> Citas { get; set; } = new List<Cita>();
  public ICollection<BloqueoMascota> BloqueoMascotas { get; set; } = new List<BloqueoMascota>();
}