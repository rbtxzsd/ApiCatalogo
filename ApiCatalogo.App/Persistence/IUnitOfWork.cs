using ApiCatalogo.Domain.Interfaces.Repository;

namespace ApiCatalogo.App.Persistence;

public interface IUnitOfWork
{
    IProdutosRepository ProdutosRepository { get; }
    ICategoriasRepository CategoriasRepository { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
