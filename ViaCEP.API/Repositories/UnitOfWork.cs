using ViaCEP.API.Context;

namespace ViaCEP.API.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private IEnderecoRepository? _enderecoRepo;
    public AppDbContext _context;
    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IEnderecoRepository EnderecoRepository
    {
        get
        {
            return _enderecoRepo ??= new EnderecoRepository(_context);
        }
    }

    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
