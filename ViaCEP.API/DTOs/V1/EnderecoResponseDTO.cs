namespace ViaCEP.API.DTOs.V1;

public record EnderecoResponseDTO
(
    int EnderecoId,
    string Cep,
    string Logradouro,
    string Complemento,
    string Unidade,
    string Bairro,
    string Localidade,
    string Uf,
    string Estado,
    string Regiao,
    string Ibge,
    string Gia,
    string Ddd,
    string Siafi
);
