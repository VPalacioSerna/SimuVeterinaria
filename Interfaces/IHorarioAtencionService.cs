using SimuVeterianaria.DTO.HorarioAtencionDTO;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Interfaces;

public interface IHorarioAtencionService
{
  Task<ServiceResponse<IEnumerable<HorarioAtencionResponseDTO>>> GetByVeterinario(int veterinarioId);
  Task<ServiceResponse<HorarioAtencionResponseDTO>> GetById(int id);
  Task<ServiceResponse<HorarioAtencionResponseDTO>> Create(CreateHorarioAtencionDTO dto);
  Task<ServiceResponse<HorarioAtencionResponseDTO>> Update(UpdateHorarioAtencionDTO dto);
  Task<ServiceResponse<HorarioAtencionResponseDTO>> Delete(int id);
}