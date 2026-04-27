using SimuVeterianaria.DTO.VeterinarioDTO;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Interfaces;

public interface IVeterinarioService
{
  Task<ServiceResponse<IEnumerable<VeterinarioResponseDTO>>> GetAll();
  Task<ServiceResponse<VeterinarioResponseDTO>> GetById(int id);
  Task<ServiceResponse<VeterinarioResponseDTO>> Create(CreateVeterinarioDTO dto);
  Task<ServiceResponse<VeterinarioResponseDTO>> Update(UpdateVeterinarioDTO dto);
  Task<ServiceResponse<VeterinarioResponseDTO>> Delete(int id);
}