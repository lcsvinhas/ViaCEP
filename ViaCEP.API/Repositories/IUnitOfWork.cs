namespace ViaCEP.API.Repositories;

public interface IUnitOfWork
{
    IEnderecoRepository EnderecoRepository { get; }
    Task CommitAsync();
}
