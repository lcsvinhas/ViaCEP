using ViaCEP.API.Context;
using ViaCEP.API.Models;

namespace ViaCEP.API.Repositories;

public class EnderecoRepository : Repository<Endereco>, IEnderecoRepository
{
    public EnderecoRepository(AppDbContext context) : base(context)
    {
    }
}
