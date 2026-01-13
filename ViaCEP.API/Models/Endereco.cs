namespace ViaCEP.API.Models;

public class Endereco
{
    public int EnderecoId { get; set; }
    public string Cep { get; set; } = null!;
    public string Logradouro { get; set; } = null!;
    public string? Complemento { get; set; }
    public string? Unidade { get; set; }
    public string Bairro { get; set; } = null!;
    public string Localidade { get; set; } = null!;
    public string Uf { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public string Regiao { get; set; } = null!;
    public string? Ibge { get; set; }
    public string? Gia { get; set; }
    public int Ddd { get; set; }
    public string? Siafi { get; set; }
}
