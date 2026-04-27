using Microsoft.EntityFrameworkCore;
using SimuVeterianaria.Data;
using SimuVeterianaria.DTO.HorarioAtencionDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Models;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Services;

public class HorarioAtencionService : IHorarioAtencionService
{
  private readonly AppDbContext _context;

  public HorarioAtencionService(AppDbContext context)
  {
    _context = context;
  }
  
  public async Task<ServiceResponse<IEnumerable<HorarioAtencionResponseDTO>>> GetByVeterinario(int veterinarioId)
  {
    try
    {
      var horarios = await _context.HorarioAtenciones
        .Where(h => h.Veterinario_id == veterinarioId)
        .Include(h => h.Veterinarios)
        .Select(h => new HorarioAtencionResponseDTO
        {
          Id                = h.Id,
          Dia               = h.Dia,
          HoraInicio        = h.HoraInicio,
          HoraFin           = h.HoraFin,
          Veterinario_id    = h.Veterinario_id,
          NombreVeterinario = h.Veterinarios.Nombre
        }).ToListAsync();

      return ServiceResponse<IEnumerable<HorarioAtencionResponseDTO>>.Ok(horarios);
    }
    catch (Exception e)
    {
      return ServiceResponse<IEnumerable<HorarioAtencionResponseDTO>>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<HorarioAtencionResponseDTO>> GetById(int id)
  {
    try
    {
      var horario = await _context.HorarioAtenciones
        .Where(h => h.Id == id)
        .Include(h => h.Veterinarios)
        .Select(h => new HorarioAtencionResponseDTO
        {
          Id                = h.Id,
          Dia               = h.Dia,
          HoraInicio        = h.HoraInicio,
          HoraFin           = h.HoraFin,
          Veterinario_id    = h.Veterinario_id,
          NombreVeterinario = h.Veterinarios.Nombre
        }).FirstOrDefaultAsync();

      if (horario == null)
        return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, "Horario no encontrado");

      return ServiceResponse<HorarioAtencionResponseDTO>.Ok(horario, "Horario encontrado");
    }
    catch (Exception e)
    {
      return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<HorarioAtencionResponseDTO>> Create(CreateHorarioAtencionDTO dto)
    {
        try
        {
            var veterinario = await _context.Veterinarios
                .FirstOrDefaultAsync(v => v.Id == dto.Veterinario_id && v.DeletedAt == null);
            if (veterinario == null)
                return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, "Veterinario no encontrado");

            // Validar que no exista ya ese día para el mismo veterinario
            var diaOcupado = await _context.HorarioAtenciones
                .AnyAsync(h => h.Veterinario_id == dto.Veterinario_id && h.Dia == dto.Dia);
            if (diaOcupado)
                return ServiceResponse<HorarioAtencionResponseDTO>.Error(null,
                    $"El veterinario ya tiene un horario asignado para el {dto.Dia}");

            // Validar que HoraFin sea mayor que HoraInicio
            if (dto.HoraFin <= dto.HoraInicio)
                return ServiceResponse<HorarioAtencionResponseDTO>.Error(null,
                    "La hora de fin debe ser mayor a la hora de inicio");

            var horario = new HorarioAtencion
            {
                Veterinario_id = dto.Veterinario_id,
                Dia            = dto.Dia,
                HoraInicio     = dto.HoraInicio,
                HoraFin        = dto.HoraFin
            };

            await _context.HorarioAtenciones.AddAsync(horario);
            await _context.SaveChangesAsync();

            return ServiceResponse<HorarioAtencionResponseDTO>.Ok(new HorarioAtencionResponseDTO
            {
                Id                = horario.Id,
                Dia               = horario.Dia,
                HoraInicio        = horario.HoraInicio,
                HoraFin           = horario.HoraFin,
                Veterinario_id    = horario.Veterinario_id,
                NombreVeterinario = veterinario.Nombre
            }, "Horario creado exitosamente");
        }
        catch (Exception e)
        {
            return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, e.Message);
        }
    }
  
  public async Task<ServiceResponse<HorarioAtencionResponseDTO>> Update(UpdateHorarioAtencionDTO dto)
  {
    try
    {
      var horario = await _context.HorarioAtenciones
        .Include(h => h.Veterinarios)
        .FirstOrDefaultAsync(h => h.Id == dto.Id);

      if (horario == null)
        return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, "Horario no encontrado");

      // Validar duplicado de día excluyendo el propio registro
      var diaOcupado = await _context.HorarioAtenciones
        .AnyAsync(h => h.Veterinario_id == dto.Veterinario_id &&
                       h.Dia == dto.Dia &&
                       h.Id != dto.Id);
      if (diaOcupado)
        return ServiceResponse<HorarioAtencionResponseDTO>.Error(null,
          $"El veterinario ya tiene un horario asignado para el {dto.Dia}");

      if (dto.HoraFin <= dto.HoraInicio)
        return ServiceResponse<HorarioAtencionResponseDTO>.Error(null,
          "La hora de fin debe ser mayor a la hora de inicio");

      horario.Dia        = dto.Dia;
      horario.HoraInicio = dto.HoraInicio;
      horario.HoraFin    = dto.HoraFin;

      await _context.SaveChangesAsync();

      return ServiceResponse<HorarioAtencionResponseDTO>.Ok(new HorarioAtencionResponseDTO
      {
        Id                = horario.Id,
        Dia               = horario.Dia,
        HoraInicio        = horario.HoraInicio,
        HoraFin           = horario.HoraFin,
        Veterinario_id    = horario.Veterinario_id,
        NombreVeterinario = horario.Veterinarios.Nombre
      }, "Horario actualizado exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<HorarioAtencionResponseDTO>> Delete(int id)
  {
    try
    {
      var horario = await _context.HorarioAtenciones
        .FirstOrDefaultAsync(h => h.Id == id);

      if (horario == null)
        return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, "Horario no encontrado");

      _context.HorarioAtenciones.Remove(horario);
      await _context.SaveChangesAsync();

      return ServiceResponse<HorarioAtencionResponseDTO>.Ok(null, "Horario eliminado exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<HorarioAtencionResponseDTO>.Error(null, e.Message);
    }
  }
  
  
}