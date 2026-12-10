using ApiCatalogo.App.Persistence;
using ApiCatalogo.Domain.Interfaces.Repository;
using ApiCatalogo.Repository.Database.Context;

namespace ApiCatalogo.Repository.Database.UnitOfWork;

public class UnitOfWork(
    AppDbContext dbContext,
    ICategoriasRepository categoriaRepository,
    IProdutosRepository produtosRepository) : IUnitOfWork
{
    public IProdutosRepository ProdutosRepository { get; } = produtosRepository;

    public ICategoriasRepository CategoriasRepository { get; } = categoriaRepository;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
