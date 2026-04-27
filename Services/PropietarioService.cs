using Microsoft.EntityFrameworkCore;
using SimuVeterianaria.Data;
using SimuVeterianaria.DTO.PropietarioDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Models;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Services;

public class PropietarioService : IPropietarioService
{
 private readonly AppDbContext _context;

 public PropietarioService(AppDbContext context)
 {
  _context = context;
 }

 public async Task<ServiceResponse<IEnumerable<PropietarioResponseDTO>>> GetAll()
 {
  try
  {
   var propietarios = await _context.Propietarios
    .Where(p => p.DeletedAt == null)
    .Select(p => new PropietarioResponseDTO
    {
     Id = p.Id,
     Nombre = p.Nombre,
     Documento = p.Documento,
     Telefono = p.Telefono,
     Email = p.Email,
     CreatedAt = p.CreatedAt
    }).ToListAsync();
   
   return ServiceResponse<IEnumerable<PropietarioResponseDTO>>.Ok(propietarios);
  }
  catch (Exception e)
  {
   return ServiceResponse<IEnumerable<PropietarioResponseDTO>>.Error(null, e.Message);
  }
 }

 public async Task<ServiceResponse<PropietarioResponseDTO>> GetById(int id)
 {
  try
  {
   var propietario = await _context.Propietarios
    .Where(p => p.Id == id && p.DeletedAt == null)
    .Select(p => new PropietarioResponseDTO
    {
     Id = p.Id,
     Nombre = p.Nombre,
     Documento = p.Documento,
     Telefono = p.Telefono,
     Email = p.Email,
     CreatedAt = p.CreatedAt
    }).FirstOrDefaultAsync();
  
   return ServiceResponse<PropietarioResponseDTO>.Ok(propietario, "Propietario encontrado");
  }
  catch (Exception e)
  {
   return ServiceResponse<PropietarioResponseDTO>.Error(null, e.Message);
  }
  
 }
 
 public async Task<ServiceResponse<PropietarioResponseDTO>> Create(CreatePropietarioDTO dto)
 {
  try
  {
   var existe = await _context.Propietarios
    .AnyAsync(p => p.Documento == dto.Documento && p.DeletedAt == null);
   if (existe)
    return ServiceResponse<PropietarioResponseDTO>.Error(null, "Ya existe un propietario con ese documento");

   var propietario = new Propietario
   {
    Nombre    = dto.Nombre,
    Documento = dto.Documento,
    Telefono  = dto.Telefono,
    Email     = dto.Email,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
   };

   await _context.Propietarios.AddAsync(propietario);
   await _context.SaveChangesAsync();

   return ServiceResponse<PropietarioResponseDTO>.Ok(new PropietarioResponseDTO
   {
    Id        = propietario.Id,
    Nombre    = propietario.Nombre,
    Documento = propietario.Documento,
    Telefono  = propietario.Telefono,
    Email     = propietario.Email,
    CreatedAt = propietario.CreatedAt
   }, "Propietario creado exitosamente");
  }
  catch (Exception e)
  {
   return ServiceResponse<PropietarioResponseDTO>.Error(null, e.Message);
  }
 }
 
 public async Task<ServiceResponse<PropietarioResponseDTO>> Update(UpdatePropietarioDTO dto)
{
    try
    {
        var propietario = await _context.Propietarios
            .FirstOrDefaultAsync(p => p.Id == dto.Id && p.DeletedAt == null);
        if (propietario == null)
            return ServiceResponse<PropietarioResponseDTO>.Error(null, "Propietario no encontrado");

        var documentoDuplicado = await _context.Propietarios
            .AnyAsync(p => p.Documento == dto.Documento && p.Id != dto.Id && p.DeletedAt == null);
        if (documentoDuplicado)
            return ServiceResponse<PropietarioResponseDTO>.Error(null, "Ya existe otro propietario con ese documento");

        propietario.Nombre    = dto.Nombre;
        propietario.Documento = dto.Documento;
        propietario.Telefono  = dto.Telefono;
        propietario.Email     = dto.Email;
        propietario.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return ServiceResponse<PropietarioResponseDTO>.Ok(new PropietarioResponseDTO
        {
            Id        = propietario.Id,
            Nombre    = propietario.Nombre,
            Documento = propietario.Documento,
            Telefono  = propietario.Telefono,
            Email     = propietario.Email,
            CreatedAt = propietario.CreatedAt
        }, "Propietario actualizado exitosamente");
    }
    catch (Exception e)
    {
        return ServiceResponse<PropietarioResponseDTO>.Error(null, e.Message);
    }
}

public async Task<ServiceResponse<PropietarioResponseDTO>> Delete(int id)
{
    try
    {
        var propietario = await _context.Propietarios
            .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
        if (propietario == null)
            return ServiceResponse<PropietarioResponseDTO>.Error(null, "Propietario no encontrado");

        // Soft delete
        propietario.DeletedAt = DateTime.Now;
        propietario.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return ServiceResponse<PropietarioResponseDTO>.Ok(null, "Propietario eliminado exitosamente");
    }
    catch (Exception e)
    {
        return ServiceResponse<PropietarioResponseDTO>.Error(null, e.Message);
    }
}
 
 
 
} //fin class