using AutoMapper;
using ViaCEP.API.DTOs.V1;
using ViaCEP.API.Exceptions;
using ViaCEP.API.Models;
using ViaCEP.API.Repositories;

namespace ViaCEP.API.Services;

public class EnderecoService : IEnderecoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EnderecoService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<EnderecoResponseDTO>> GetAllAsync()
    {
        var enderecos = await _unitOfWork.EnderecoRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<EnderecoResponseDTO>>(enderecos);
    }

    public async Task<EnderecoResponseDTO> GetByCepAsync(string cep)
    {
        var endereco = await _unitOfWork.EnderecoRepository.GetAsync(e => e.Cep == cep);

        if (endereco is null)
        {
            throw new NotFoundException($"Endereço com CEP '{cep}' não encontrado.");
        }

        return _mapper.Map<EnderecoResponseDTO>(endereco);
    }

    public async Task<EnderecoResponseDTO> GetByIdAsync(int id)
    {
        var endereco = await _unitOfWork.EnderecoRepository.GetAsync(e => e.EnderecoId == id);

        if (endereco is null)
        {
            throw new NotFoundException($"Endereço com id '{id}' não encontrado.");
        }

        return _mapper.Map<EnderecoResponseDTO>(endereco);
    }

    public async Task<EnderecoResponseDTO> CreateAsync(EnderecoRequestDTO request)
    {
        var enderecoExistente = await _unitOfWork.EnderecoRepository.GetAsync(e => e.Logradouro.ToLower() == request.Logradouro.ToLower());

        if (enderecoExistente is not null)
        {
            throw new BadRequestException($"Endereço '{request.Logradouro}' já existe.");
        }

        var novoEndereco = _mapper.Map<Endereco>(request);
        _unitOfWork.EnderecoRepository.Create(novoEndereco);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<EnderecoResponseDTO>(novoEndereco);
    }

    public async Task<EnderecoResponseDTO> UpdateAsync(int id, EnderecoRequestDTO request)
    {
        var enderecoExistente = await _unitOfWork.EnderecoRepository.GetAsync(e => e.EnderecoId == id);

        if (enderecoExistente is null)
        {
            throw new NotFoundException($"Endereço com id '{id}' não encontrado.");
        }

        _mapper.Map(request, enderecoExistente);
        _unitOfWork.EnderecoRepository.Update(enderecoExistente);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<EnderecoResponseDTO>(enderecoExistente);
    }
    public async Task DeleteAsync(int id)
    {
        var enderecoExistente = await _unitOfWork.EnderecoRepository.GetAsync(e => e.EnderecoId == id);

        if (enderecoExistente is null)
        {
            throw new NotFoundException($"Endereço com id '{id}' não encontrado.");
        }

        _unitOfWork.EnderecoRepository.Delete(enderecoExistente);
        await _unitOfWork.CommitAsync();
    }
}
