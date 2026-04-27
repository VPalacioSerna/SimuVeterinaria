using SimuVeterianaria.DTO.CitaDTO;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Interfaces;

public interface ICitaService
{
  Task<ServiceResponse<IEnumerable<CitaResponseDTO>>> GetAll();
  Task<ServiceResponse<CitaResponseDTO>> GetById(int id);
  Task<ServiceResponse<CitaResponseDTO>> Create(CreateCitaDTO dto);
  Task<ServiceResponse<CitaResponseDTO>> Update(UpdateCitaDTO dto);
  Task<ServiceResponse<CitaResponseDTO>> Delete(int id);
}