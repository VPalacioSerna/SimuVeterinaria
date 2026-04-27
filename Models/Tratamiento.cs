using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public class Tratamiento
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(1000)]
  public string Diagnostico { get; set; } = string.Empty;

  [Required]
  [MaxLength(1000)]
  public string Observaciones { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  
  //navegacion
  public int Cita_id { get; set; }
  public Cita? Citas { get; set; }
  
  public ICollection<TratamientoMedico> TratamientosMedicos { get; set; } = new List<TratamientoMedico>();
}