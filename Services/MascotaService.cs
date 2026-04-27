using Microsoft.EntityFrameworkCore;
using SimuVeterianaria.Data;
using SimuVeterianaria.DTO.MascotaDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Models;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Services;

public class MascotaService : IMascotaService
{
  private readonly AppDbContext _context;

  public MascotaService(AppDbContext context)
  {
    _context = context;
  }
  
  public async Task<ServiceResponse<IEnumerable<MascotaResponseDTO>>> GetAll()
  {
    try
    {
      var mascotas = await _context.Mascotas
        .Where(m => m.DeletedAt == null)
        .Include(m => m.Propietarios)
        .Select(m => new MascotaResponseDTO
        {
          Id                 = m.Id,
          Nombre             = m.Nombre,
          Especie            = m.Especie,
          Raza               = m.Raza,
          Edad               = m.Edad,
          Peso               = m.Peso,
          Propietario_id     = m.Propietario_id,
          NombrePropietario  = m.Propietarios != null ? m.Propietarios.Nombre : "Propietario eliminado",
          CreatedAt          = m.CreatedAt
        }).ToListAsync();

      return ServiceResponse<IEnumerable<MascotaResponseDTO>>.Ok(mascotas);
    }
    catch (Exception e)
    {
      return ServiceResponse<IEnumerable<MascotaResponseDTO>>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<MascotaResponseDTO>> GetById(int id)
  {
    try
    {
      var mascota = await _context.Mascotas
        .Where(m => m.Id == id && m.DeletedAt == null)
        .Include(m => m.Propietarios)
        .Select(m => new MascotaResponseDTO
        {
          Id                = m.Id,
          Nombre            = m.Nombre,
          Especie           = m.Especie,
          Raza              = m.Raza,
          Edad              = m.Edad,
          Peso              = m.Peso,
          Propietario_id    = m.Propietario_id,
          NombrePropietario = m.Propietarios != null ? m.Propietarios.Nombre : "Propietario eliminado",
          CreatedAt         = m.CreatedAt
        }).FirstOrDefaultAsync();

      if (mascota == null)
        return ServiceResponse<MascotaResponseDTO>.Error(null, "Mascota no encontrada");

      return ServiceResponse<MascotaResponseDTO>.Ok(mascota, "Mascota encontrada");
    }
    catch (Exception e)
    {
      return ServiceResponse<MascotaResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<MascotaResponseDTO>> Create(CreateMascotaDTO dto)
  {
    try
    {
      var propietario = await _context.Propietarios
        .FirstOrDefaultAsync(p => p.Id == dto.Propietario_id && p.DeletedAt == null);
      if (propietario == null)
        return ServiceResponse<MascotaResponseDTO>.Error(null, "Propietario no encontrado");

      var mascota = new Mascota
      {
        Nombre         = dto.Nombre,
        Especie        = dto.Especie,
        Raza           = dto.Raza,
        Edad           = dto.Edad,
        Peso           = dto.Peso,
        Propietario_id = dto.Propietario_id,
        CreatedAt      = DateTime.Now,
        UpdatedAt      = DateTime.Now
      };

      await _context.Mascotas.AddAsync(mascota);
      await _context.SaveChangesAsync();

      return ServiceResponse<MascotaResponseDTO>.Ok(new MascotaResponseDTO
      {
        Id                = mascota.Id,
        Nombre            = mascota.Nombre,
        Especie           = mascota.Especie,
        Raza              = mascota.Raza,
        Edad              = mascota.Edad,
        Peso              = mascota.Peso,
        Propietario_id    = mascota.Propietario_id,
        NombrePropietario = propietario.Nombre,
        CreatedAt         = mascota.CreatedAt
      }, "Mascota creada exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<MascotaResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<MascotaResponseDTO>> Update(UpdateMascotaDTO dto)
  {
    try
    {
      var mascota = await _context.Mascotas
        .FirstOrDefaultAsync(m => m.Id == dto.Id && m.DeletedAt == null);
      if (mascota == null)
        return ServiceResponse<MascotaResponseDTO>.Error(null, "Mascota no encontrada");

      var propietario = await _context.Propietarios
        .FirstOrDefaultAsync(p => p.Id == dto.Propietario_id && p.DeletedAt == null);
      if (propietario == null)
        return ServiceResponse<MascotaResponseDTO>.Error(null, "Propietario no encontrado");

      mascota.Nombre         = dto.Nombre;
      mascota.Especie        = dto.Especie;
      mascota.Raza           = dto.Raza;
      mascota.Edad           = dto.Edad;
      mascota.Peso           = dto.Peso;
      mascota.Propietario_id = dto.Propietario_id;
      mascota.UpdatedAt      = DateTime.Now;

      await _context.SaveChangesAsync();

      return ServiceResponse<MascotaResponseDTO>.Ok(new MascotaResponseDTO
      {
        Id                = mascota.Id,
        Nombre            = mascota.Nombre,
        Especie           = mascota.Especie,
        Raza              = mascota.Raza,
        Edad              = mascota.Edad,
        Peso              = mascota.Peso,
        Propietario_id    = mascota.Propietario_id,
        NombrePropietario = propietario.Nombre,
        CreatedAt         = mascota.CreatedAt
      }, "Mascota actualizada exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<MascotaResponseDTO>.Error(null, e.Message);
    }
  }
  
  public async Task<ServiceResponse<MascotaResponseDTO>> Delete(int id)
  {
    try
    {
      var mascota = await _context.Mascotas
        .FirstOrDefaultAsync(m => m.Id == id && m.DeletedAt == null);
      if (mascota == null)
        return ServiceResponse<MascotaResponseDTO>.Error(null, "Mascota no encontrada");

      mascota.DeletedAt = DateTime.Now;
      mascota.UpdatedAt = DateTime.Now;

      await _context.SaveChangesAsync();

      return ServiceResponse<MascotaResponseDTO>.Ok(null, "Mascota eliminada exitosamente");
    }
    catch (Exception e)
    {
      return ServiceResponse<MascotaResponseDTO>.Error(null, e.Message);
    }
  }
  
}