using Microsoft.EntityFrameworkCore;
using SimuVeterianaria.Data;
using SimuVeterianaria.DTO.CitaDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Models;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Services;

public class CitaService : ICitaService
{
  private readonly AppDbContext _context;

  public CitaService(AppDbContext context)
  {
    _context = context;
  }
  
  public async Task<ServiceResponse<IEnumerable<CitaResponseDTO>>> GetAll()
  {
    try
    {
      var citas = await _context.Citas
        .Where(c => c.DeletedAt == null)
        .Include(c => c.Mascotas)
        .Include(c => c.Veterinarios)
        .Select(c => new CitaResponseDTO
        {
          Id                 = c.Id,
          FechaInicio        = c.FechaInicio,
          FechaFin           = c.FechaFin,
          Estado             = c.Estado.ToString(),
          Mascota_id         = c.Mascota_id,
          NombreMascota      = c.Mascotas.Nombre,
          Veterinario_id     = c.Veterinario_id,
          NombreVeterinario  = c.Veterinarios.Nombre,
          CreatedAt          = c.CreatedAt
        }).ToListAsync();

      return ServiceResponse<IEnumerable<CitaResponseDTO>>.Ok(citas);
    }
    catch (Exception e)
    {
      return ServiceResponse<IEnumerable<CitaResponseDTO>>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<CitaResponseDTO>> GetById(int id)
  {
    try
    {
      var cita = await _context.Citas
        .Where(c => c.Id == id && c.DeletedAt == null)
        .Include(c => c.Mascotas)
        .Include(c => c.Veterinarios)
        .Select(c => new CitaResponseDTO
        {
          Id                = c.Id,
          FechaInicio       = c.FechaInicio,
          FechaFin          = c.FechaFin,
          Estado            = c.Estado.ToString(),
          Mascota_id        = c.Mascota_id,
          NombreMascota     = c.Mascotas.Nombre,
          Veterinario_id    = c.Veterinario_id,
          NombreVeterinario = c.Veterinarios.Nombre,
          CreatedAt         = c.CreatedAt
        }).FirstOrDefaultAsync();

      if (cita == null)
        return ServiceResponse<CitaResponseDTO>.Error(null, "Cita no encontrada");

      return ServiceResponse<CitaResponseDTO>.Ok(cita, "Cita encontrada");
    }
    catch (Exception e)
    {
      return ServiceResponse<CitaResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<CitaResponseDTO>> Create(CreateCitaDTO dto)
    {
        try
        {
            // 1. Validar que existan mascota y veterinario
            var mascota = await _context.Mascotas
                .FirstOrDefaultAsync(m => m.Id == dto.Mascota_id && m.DeletedAt == null);
            if (mascota == null)
                return ServiceResponse<CitaResponseDTO>.Error(null, "Mascota no encontrada");

            var veterinario = await _context.Veterinarios
                .FirstOrDefaultAsync(v => v.Id == dto.Veterinario_id && v.DeletedAt == null);
            if (veterinario == null)
                return ServiceResponse<CitaResponseDTO>.Error(null, "Veterinario no encontrado");

            // 2. Validar que FechaFin sea mayor que FechaInicio
            if (dto.FechaFin <= dto.FechaInicio)
                return ServiceResponse<CitaResponseDTO>.Error(null,
                    "La fecha de fin debe ser mayor a la fecha de inicio");

            // 3. Obtener el DiaSemana correspondiente a la fecha elegida
            var diaSemana = dto.FechaInicio.DayOfWeek switch
            {
                DayOfWeek.Monday    => DiaSemana.Lunes,
                DayOfWeek.Tuesday   => DiaSemana.Martes,
                DayOfWeek.Wednesday => DiaSemana.Miercoles,
                DayOfWeek.Thursday  => DiaSemana.Jueves,
                DayOfWeek.Friday    => DiaSemana.Viernes,
                DayOfWeek.Saturday  => DiaSemana.Sabado,
                DayOfWeek.Sunday    => DiaSemana.Domingo,
                _ => throw new Exception("Día no reconocido")
            };

            // 4. Verificar que el veterinario atiende ese día y en ese rango de horas
            var horaInicioCita = TimeOnly.FromDateTime(dto.FechaInicio);
            var horaFinCita    = TimeOnly.FromDateTime(dto.FechaFin);

            var horario = await _context.HorarioAtenciones
                .FirstOrDefaultAsync(h => h.Veterinario_id == dto.Veterinario_id &&
                                          h.Dia == diaSemana);
            if (horario == null)
                return ServiceResponse<CitaResponseDTO>.Error(null,
                    $"El veterinario no atiende los {diaSemana}");

            if (horaInicioCita < horario.HoraInicio || horaFinCita > horario.HoraFin)
                return ServiceResponse<CitaResponseDTO>.Error(null,
                    $"La cita debe estar dentro del horario de atención: " +
                    $"{horario.HoraInicio} - {horario.HoraFin}");

            // 5. Verificar que no haya otra cita del mismo veterinario que se solape
            var citaSolapada = await _context.Citas
                .AnyAsync(c => c.Veterinario_id == dto.Veterinario_id  &&
                               c.DeletedAt      == null                &&
                               c.Estado         != EstadoCita.Cancelada &&
                               c.FechaInicio    < dto.FechaFin         &&
                               c.FechaFin       > dto.FechaInicio);
            if (citaSolapada)
                return ServiceResponse<CitaResponseDTO>.Error(null,
                    "El veterinario ya tiene una cita en ese horario");

            var cita = new Cita
            {
                Mascota_id    = dto.Mascota_id,
                Veterinario_id = dto.Veterinario_id,
                FechaInicio   = dto.FechaInicio,
                FechaFin      = dto.FechaFin,
                Estado        = EstadoCita.Programada,
                CreatedAt     = DateTime.Now,
                UpdatedAt     = DateTime.Now
            };

            await _context.Citas.AddAsync(cita);
            await _context.SaveChangesAsync();

            return ServiceResponse<CitaResponseDTO>.Ok(new CitaResponseDTO
            {
                Id                = cita.Id,
                FechaInicio       = cita.FechaInicio,
                FechaFin          = cita.FechaFin,
                Estado            = cita.Estado.ToString(),
                Mascota_id        = cita.Mascota_id,
                NombreMascota     = mascota.Nombre,
                Veterinario_id    = cita.Veterinario_id,
                NombreVeterinario = veterinario.Nombre,
                CreatedAt         = cita.CreatedAt
            }, "Cita creada exitosamente");
        }
        catch (Exception e)
        {
            return ServiceResponse<CitaResponseDTO>.Error(null, e.Message);
        }
    }
  
  public async Task<ServiceResponse<CitaResponseDTO>> Update(UpdateCitaDTO dto)
    {
        try
        {
            var cita = await _context.Citas
                .Include(c => c.Mascotas)
                .Include(c => c.Veterinarios)
                .FirstOrDefaultAsync(c => c.Id == dto.Id && c.DeletedAt == null);

            if (cita == null)
                return ServiceResponse<CitaResponseDTO>.Error(null, "Cita no encontrada");

            // No permitir editar citas ya canceladas o atendidas
            if (cita.Estado == EstadoCita.Cancelada || cita.Estado == EstadoCita.Atendida)
                return ServiceResponse<CitaResponseDTO>.Error(null,
                    "No se puede modificar una cita cancelada o atendida");

            if (dto.FechaFin <= dto.FechaInicio)
                return ServiceResponse<CitaResponseDTO>.Error(null,
                    "La fecha de fin debe ser mayor a la fecha de inicio");

            // Re-validar solapamiento si cambian las fechas, excluyendo la propia cita
            if (dto.FechaInicio != cita.FechaInicio || dto.FechaFin != cita.FechaFin)
            {
                var citaSolapada = await _context.Citas
                    .AnyAsync(c => c.Veterinario_id == cita.Veterinario_id &&
                                   c.Id             != dto.Id              &&
                                   c.DeletedAt      == null                &&
                                   c.Estado         != EstadoCita.Cancelada &&
                                   c.FechaInicio    < dto.FechaFin         &&
                                   c.FechaFin       > dto.FechaInicio);
                if (citaSolapada)
                    return ServiceResponse<CitaResponseDTO>.Error(null,
                        "El veterinario ya tiene una cita en ese horario");
            }

            cita.FechaInicio = dto.FechaInicio;
            cita.FechaFin    = dto.FechaFin;
            cita.Estado      = dto.Estado;
            cita.UpdatedAt   = DateTime.Now;

            await _context.SaveChangesAsync();

            return ServiceResponse<CitaResponseDTO>.Ok(new CitaResponseDTO
            {
                Id                = cita.Id,
                FechaInicio       = cita.FechaInicio,
                FechaFin          = cita.FechaFin,
                Estado            = cita.Estado.ToString(),
                Mascota_id        = cita.Mascota_id,
                NombreMascota     = cita.Mascotas.Nombre,
                Veterinario_id    = cita.Veterinario_id,
                NombreVeterinario = cita.Veterinarios.Nombre,
                CreatedAt         = cita.CreatedAt
            }, "Cita actualizada exitosamente");
        }
        catch (Exception e)
        {
            return ServiceResponse<CitaResponseDTO>.Error(null, e.Message);
        }
    }
  
    public async Task<ServiceResponse<CitaResponseDTO>> Delete(int id)
    {
        try
        {
            var cita = await _context.Citas
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (cita == null)
                return ServiceResponse<CitaResponseDTO>.Error(null, "Cita no encontrada");

            // Soft delete solo si está programada
            if (cita.Estado != EstadoCita.Programada)
                return ServiceResponse<CitaResponseDTO>.Error(null,
                    "Solo se pueden eliminar citas programadas");

            cita.DeletedAt = DateTime.Now;
            cita.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return ServiceResponse<CitaResponseDTO>.Ok(null, "Cita eliminada exitosamente");
        }
        catch (Exception e)
        {
            return ServiceResponse<CitaResponseDTO>.Error(null, e.Message);
        }
    }
  
}