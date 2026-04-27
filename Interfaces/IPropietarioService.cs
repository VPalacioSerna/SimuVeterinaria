using SimuVeterianaria.DTO.PropietarioDTO;
using SimuVeterianaria.Response;

namespace SimuVeterianaria.Interfaces;

public interface IPropietarioService
{
  Task<ServiceResponse<IEnumerable<PropietarioResponseDTO>>> GetAll();
  Task<ServiceResponse<PropietarioResponseDTO>> GetById(int id);
  Task<ServiceResponse<PropietarioResponseDTO>> Create(CreatePropietarioDTO dto);
  Task<ServiceResponse<PropietarioResponseDTO>> Update(UpdatePropietarioDTO dto);
  Task<ServiceResponse<PropietarioResponseDTO>> Delete(int id);
}