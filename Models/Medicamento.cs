using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public class Medicamento
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(100)]
  public string Nombre { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  
  public ICollection<TratamientoMedico> TratamientosMedicos { get; set; } = new List<TratamientoMedico>();
  
}