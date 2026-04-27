using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public class TratamientoMedico
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(100)]
  public string Dosis { get; set; } = string.Empty;

  [Required]
  [MaxLength(100)]
  public string Frecuencia { get; set; } = string.Empty;
  
  //navegacion
  public int Tratamiento_id { get; set; }
  public Tratamiento Tratamiento { get; set; }

  public int Medicamento_id { get; set; }
  public Medicamento Medicamento { get; set; }
}

