using Microsoft.EntityFrameworkCore;
using SimuVeterianaria.Data;
using SimuVeterianaria.DTO.HorarioAtencionDTO;
using SimuVeterianaria.DTO.VeterinarioDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Models;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Services;

public class VeterinarioService : IVeterinarioService
{
  private readonly AppDbContext _context;

  public VeterinarioService(AppDbContext context)
  {
    _context = context;
  }
  
  public async Task<ServiceResponse<IEnumerable<VeterinarioResponseDTO>>> GetAll()
  {
    try
    {
      var veterinarios = await _context.Veterinarios
        .Where(v => v.DeletedAt == null)
        .Include(v => v.HorarioAtenciones)
        .Select(v => new VeterinarioResponseDTO
        {
          Id          = v.Id,
          Nombre      = v.Nombre,
          Especialidad = v.Especialidad,
          CreatedAt   = v.CreatedAt,
          Horarios    = v.HorarioAtenciones
              //envia los datos de los horarios de atencion
            .Select(h => new HorarioAtencionResponseDTO
            {
              Id               = h.Id,
              Dia              = h.Dia,
              HoraInicio       = h.HoraInicio,
              HoraFin          = h.HoraFin,
              Veterinario_id   = h.Veterinario_id,
              NombreVeterinario = v.Nombre
            }).ToList()
        }).ToListAsync();

      return ServiceResponse<IEnumerable<VeterinarioResponseDTO>>.Ok(veterinarios);
    }
    catch (Exception e)
    {
      return ServiceResponse<IEnumerable<VeterinarioResponseDTO>>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<VeterinarioResponseDTO>> GetById(int id)
  {
    try
    {
      var veterinario = await _context.Veterinarios
        .Where(v => v.Id == id && v.DeletedAt == null)
        .Include(v => v.HorarioAtenciones)
        .Select(v => new VeterinarioResponseDTO
        {
          Id           = v.Id,
          Nombre       = v.Nombre,
          Especialidad = v.Especialidad,
          CreatedAt    = v.CreatedAt,
          Horarios     = v.HorarioAtenciones
            .Select(h => new HorarioAtencionResponseDTO
            {
              Id                = h.Id,
              Dia               = h.Dia,
              HoraInicio        = h.HoraInicio,
              HoraFin           = h.HoraFin,
              Veterinario_id    = h.Veterinario_id,
              NombreVeterinario = v.Nombre
            }).ToList()
        }).FirstOrDefaultAsync();

      if (veterinario == null)
        return ServiceResponse<VeterinarioResponseDTO>.Error(null, "Veterinario no encontrado");

      return ServiceResponse<VeterinarioResponseDTO>.Ok(veterinario, "Veterinario encontrado");
    }
    catch (Exception e)
    {
      return ServiceResponse<VeterinarioResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<VeterinarioResponseDTO>> Create(CreateVeterinarioDTO dto)
  {
    try
    {
      var veterinario = new Veterinario
      {
        Nombre       = dto.Nombre,
        Especialidad = dto.Especialidad,
        CreatedAt    = DateTime.Now,
        UpdatedAt    = DateTime.Now
      };

      await _context.Veterinarios.AddAsync(veterinario);
      await _context.SaveChangesAsync();

      return ServiceResponse<VeterinarioResponseDTO>.Ok(new VeterinarioResponseDTO
      {
        Id           = veterinario.Id,
        Nombre       = veterinario.Nombre,
        Especialidad = veterinario.Especialidad,
        CreatedAt    = veterinario.CreatedAt,
        Horarios     = new List<HorarioAtencionResponseDTO>()
      }, "Veterinario creado exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<VeterinarioResponseDTO>.Error(null, e.Message);
    }
  }

  public async Task<ServiceResponse<VeterinarioResponseDTO>> Update(UpdateVeterinarioDTO dto)
  {
    try
    {
      var veterinario = await _context.Veterinarios
        .Include(v => v.HorarioAtenciones)
        .FirstOrDefaultAsync(v => v.Id == dto.Id && v.DeletedAt == null);

      if (veterinario == null)
        return ServiceResponse<VeterinarioResponseDTO>.Error(null, "Veterinario no encontrado");

      veterinario.Nombre       = dto.Nombre;
      veterinario.Especialidad = dto.Especialidad;
      veterinario.UpdatedAt    = DateTime.Now;

      await _context.SaveChangesAsync();

      return ServiceResponse<VeterinarioResponseDTO>.Ok(new VeterinarioResponseDTO
      {
        Id           = veterinario.Id,
        Nombre       = veterinario.Nombre,
        Especialidad = veterinario.Especialidad,
        CreatedAt    = veterinario.CreatedAt,
        Horarios     = veterinario.HorarioAtenciones
          .Select(h => new HorarioAtencionResponseDTO
          {
            Id                = h.Id,
            Dia               = h.Dia,
            HoraInicio        = h.HoraInicio,
            HoraFin           = h.HoraFin,
            Veterinario_id    = h.Veterinario_id,
            NombreVeterinario = veterinario.Nombre
          }).ToList()
      }, "Veterinario actualizado exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<VeterinarioResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<VeterinarioResponseDTO>> Delete(int id)
  {
    try
    {
      var veterinario = await _context.Veterinarios
        .FirstOrDefaultAsync(v => v.Id == id && v.DeletedAt == null);

      if (veterinario == null)
        return ServiceResponse<VeterinarioResponseDTO>.Error(null, "Veterinario no encontrado");

      veterinario.DeletedAt = DateTime.Now;
      veterinario.UpdatedAt = DateTime.Now;

      await _context.SaveChangesAsync();

      return ServiceResponse<VeterinarioResponseDTO>.Ok(null, "Veterinario eliminado exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<VeterinarioResponseDTO>.Error(null, e.Message);
    }
  }
  
}