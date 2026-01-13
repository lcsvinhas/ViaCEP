using AutoMapper;
using ViaCEP.API.DTOs.V1;
using ViaCEP.API.Models;

namespace ViaCEP.API.DTOs.Mappings;

public class DTOMappingProfile : Profile
{
    public DTOMappingProfile()
    {
        CreateMap<EnderecoRequestDTO, Endereco>();
        CreateMap<Endereco, EnderecoResponseDTO>();
    }
}
