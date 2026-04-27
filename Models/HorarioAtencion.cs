using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public enum DiaSemana
{
  Lunes,
  Martes,
  Miercoles,
  Jueves,
  Viernes,
  Sabado,
  Domingo
}

public class HorarioAtencion
{
  [Key]
  public int Id { get; set; }
  
  [Required]
  public DiaSemana Dia { get; set; }

  [Required]
  public TimeOnly HoraInicio { get; set; }

  [Required]
  public TimeOnly HoraFin { get; set; }
  
  //navegacion
  public int Veterinario_id { get; set; }
  public Veterinario Veterinarios { get; set; }
}