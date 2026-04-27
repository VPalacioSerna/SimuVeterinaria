using SimuVeterianaria.DTO.MascotaDTO;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Interfaces;

public interface IMascotaService
{
  Task<ServiceResponse<IEnumerable<MascotaResponseDTO>>> GetAll();
  Task<ServiceResponse<MascotaResponseDTO>> GetById(int id);
  Task<ServiceResponse<MascotaResponseDTO>> Create(CreateMascotaDTO dto);
  Task<ServiceResponse<MascotaResponseDTO>> Update(UpdateMascotaDTO dto);
  Task<ServiceResponse<MascotaResponseDTO>> Delete(int id);
}