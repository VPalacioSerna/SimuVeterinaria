using Microsoft.EntityFrameworkCore;
using SimuVeterianaria.Models;

namespace SimuVeterianaria.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
  {
    
  }
  
  public DbSet<Propietario> Propietarios { get; set; }
  public DbSet<Mascota> Mascotas { get; set; }
  public DbSet<BloqueoMascota> BloqueoMascotas { get; set; }
  public DbSet<Cita> Citas { get; set; }
  public DbSet<Notificacion> Notificaciones { get; set; }
  public DbSet<Veterinario> Veterinarios { get; set; }
  public DbSet<HorarioAtencion> HorarioAtenciones { get; set; }
  public DbSet<Tratamiento> Tratamientos { get; set; }
  public DbSet<Medicamento> Medicamentos { get; set; }
  public DbSet<TratamientoMedico> TratamientosMedicos { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    //Propietario
    modelBuilder.Entity<Propietario>(entity =>
    {
      entity.HasIndex(p => p.Email)
        .IsUnique(); 
      entity.HasIndex(p => p.Documento)
        .IsUnique();
    });
    
    //Mascota
    modelBuilder.Entity<Mascota>(entity =>
    {
      //un propietario muchas mascotas
      entity.HasOne(m => m.Propietarios)
        .WithMany(p => p.Mascotas)
        .HasForeignKey(m => m.Propietario_id)
        .OnDelete(DeleteBehavior.Restrict);
    });
    
    //Veterinario
    modelBuilder.Entity<Veterinario>(entity =>
    {
      //no duplicar veterinarios (nombre + especialidad)
      entity.HasIndex(v => new { v.Nombre, v.Especialidad })
        .IsUnique();
    });
    
    //HorarioAtencion
    modelBuilder.Entity<HorarioAtencion>(entity =>
    {
      entity.HasOne(ha => ha.Veterinarios)
        .WithMany(v => v.HorarioAtenciones)
        .HasForeignKey(ha => ha.Veterinario_id)
        .OnDelete(DeleteBehavior.Restrict);
      
      entity.Property(ha => ha.Dia)
        .HasConversion<string>()
        .HasMaxLength(20);
    });
    
    //BloqueoMascota
    modelBuilder.Entity<BloqueoMascota>(entity =>
    {
      entity.HasOne(bm => bm.Mascotas)
        .WithMany(m =>  m.BloqueoMascotas)
        .HasForeignKey(bm => bm.Mascota_id)
        .OnDelete(DeleteBehavior.Restrict);
    });
    
    //Cita
    modelBuilder.Entity<Cita>(entity =>
    {
      //mascota -> citas
      entity.HasOne(c => c.Mascotas)
        .WithMany(m => m.Citas)
        .HasForeignKey(c => c.Mascota_id)
        .OnDelete(DeleteBehavior.Restrict);
      
      //veterinario -> cita
      entity.HasOne(c => c.Veterinarios)
        .WithMany(p => p.Citas)
        .HasForeignKey(c => c.Veterinario_id)
        .OnDelete(DeleteBehavior.Restrict);
    });
    
    //Notificacion
    modelBuilder.Entity<Notificacion>(entity =>
    {
      //cita -> notificaciones
      entity.HasOne(n => n.Cita)
        .WithMany(c => c.Notificaciones)
        .HasForeignKey(n => n.Cita_id)
        .OnDelete(DeleteBehavior.Restrict);
    });
    
    //Tratamiento
    modelBuilder.Entity<Tratamiento>(entity =>
    {
      entity.HasOne(t => t.Citas)
        .WithMany(c => c.Tratamientos)
        .HasForeignKey(t => t.Cita_id)
        .OnDelete(DeleteBehavior.Restrict);
    });
    
    //Medicamento
    modelBuilder.Entity<Medicamento>(entity =>
    {
      //no tiene nada
    });
    
    //TratamientoMedico
    modelBuilder.Entity<TratamientoMedico>(entity =>
    {
      entity.HasOne(tm => tm.Medicamento)
        .WithMany(m => m.TratamientosMedicos)
        .HasForeignKey(tm => tm.Medicamento_id)
        .OnDelete(DeleteBehavior.Restrict);
      
      entity.HasOne(tm => tm.Tratamiento)
        .WithMany(t => t.TratamientosMedicos)
        .HasForeignKey(tm => tm.Tratamiento_id)
        .OnDelete(DeleteBehavior.Restrict);
    });
    
  }
}