using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViaCEP.API.DTOs.V1;
using ViaCEP.API.Services;

namespace ViaCEP.API.Controllers.V1;

[ApiVersion("1.0")]
[Route("api/v{version:ApiVersion}/[controller]")]
[ApiController]
[Produces("application/json")]
public class EnderecoController : ControllerBase
{
    private readonly IEnderecoService _service;

    public EnderecoController(IEnderecoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtém um endereço pelo CEP.
    /// </summary>
    /// <param name="cep">CEP do endereço que deve retornar.</param>
    [HttpGet("{cep}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> GetByCepAsync(string cep) => Ok(await _service.GetByCepAsync(cep));

    /// <summary>
    /// Obtém todos os endereços.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> GetAllAsync() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtém um endereço pelo ID.
    /// </summary>
    /// <param name="id">ID do endereço que deve retornar.</param>
    [HttpGet("{id:int:min(1)}", Name = "EnderecoPorId")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> GetByIdAsync(int id) => Ok(await _service.GetByIdAsync(id));

    /// <summary>
    /// Cria um novo endereço.
    /// </summary>
    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> CreateAsync(EnderecoRequestDTO request)
    {
        var endereco = await _service.CreateAsync(request);
        return CreatedAtRoute("EnderecoPorId", new { id = endereco.EnderecoId }, endereco);
    }

    /// <summary>
    /// Atualiza um endereço existente.
    /// </summary>
    /// <param name="id">ID do endereço que será atualizado.</param>
    [Authorize(Policy = "AdminOnly")]
    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> UpdateAsync(int id, EnderecoRequestDTO request) => Ok(await _service.UpdateAsync(id, request));

    /// <summary>
    /// Exclui um endereço pelo ID.
    /// </summary>
    /// <param name="id">ID do endereço que será excluído.</param>
    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
