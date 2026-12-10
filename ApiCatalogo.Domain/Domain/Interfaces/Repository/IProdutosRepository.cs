using ApiCatalogo.Domain.Entities;

namespace ApiCatalogo.Domain.Interfaces.Repository;

public interface IProdutosRepository : IRepository<Produto>
{
    public Task<IEnumerable<Produto>> GetProdutosByCategoria(int idCategoria);
}
