using System.ComponentModel.DataAnnotations;

namespace ViaCEP.API.DTOs.V1;

public class EnderecoRequestDTO
{
    [Required(ErrorMessage = "Cep é obrigatório.")]
    [MaxLength(9, ErrorMessage = "Cep deve ter no máximo 9 caracteres.")]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "Cep em formato inválido. Digite no formato xxxxx-xxx")]
    public string Cep { get; set; } = null!;

    [Required(ErrorMessage = "Logradouro é obrigatório.")]
    [MaxLength(200, ErrorMessage = "Logradouro deve ter no máximo 100 caracteres.")]
    public string Logradouro { get; set; } = null!;

    [Required(ErrorMessage = "Bairro é obrigatório.")]
    [MaxLength(100, ErrorMessage = "Bairro deve ter no máximo 100 caracteres.")]
    public string Bairro { get; set; } = null!;

    [Required(ErrorMessage = "Localidade é obrigatório.")]
    [MaxLength(100, ErrorMessage = "Localidade deve ter no máximo 100 caracteres.")]
    public string Localidade { get; set; } = null!;

    [Required(ErrorMessage = "Uf é obrigatório.")]
    [MaxLength(2, ErrorMessage = "Uf deve ter no máximo 2 caracteres.")]
    public string Uf { get; set; } = null!;

    [Required(ErrorMessage = "Estado é obrigatório.")]
    [MaxLength(30, ErrorMessage = "Estado deve ter no máximo 30 caracteres.")]
    public string Estado { get; set; } = null!;

    [Required(ErrorMessage = "Região é obrigatório.")]
    [MaxLength(20, ErrorMessage = "Região deve ter no máximo 20 caracteres.")]
    public string Regiao { get; set; } = null!;

    [Required(ErrorMessage = "DDD é obrigatório.")]
    [Range(1, 99, ErrorMessage = "DDD deve ter no máximo 2 caracteres.")]
    public int Ddd { get; set; }
}
