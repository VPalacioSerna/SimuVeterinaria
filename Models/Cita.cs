using System.ComponentModel.DataAnnotations;

namespace SimuVeterianaria.Models;

public enum EstadoCita
{
  Programada, 
  Cancelada,
  Atendida,
  Inasistida
}

public class Cita
{
  [Key]
  public int Id { get; set; }

  [Required]
  public DateTime FechaInicio { get; set; }

  [Required]
  public DateTime FechaFin { get; set; }

  [Required]
  [MaxLength(30)]
  public EstadoCita Estado { get; set; }

  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  public DateTime? DeletedAt { get; set; }
  
  //navegacion
  public int Mascota_id { get; set; }
  public Mascota Mascotas { get; set; }
  
  public int Veterinario_id { get; set; }
  public Veterinario Veterinarios { get; set; }
  
  public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
  public ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}