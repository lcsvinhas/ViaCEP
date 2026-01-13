using ViaCEP.API.DTOs.V1;

namespace ViaCEP.API.Services;

public interface IEnderecoService : IService<EnderecoRequestDTO, EnderecoResponseDTO>
{
    Task<EnderecoResponseDTO> GetByCepAsync(string cep);
}
