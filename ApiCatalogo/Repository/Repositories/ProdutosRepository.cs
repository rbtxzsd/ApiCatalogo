using ApiCatalogo.Domain.Entities;
using ApiCatalogo.Domain.Interfaces.Repository;
using ApiCatalogo.Repository.Database.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiCatalogo.Repository.Repositories;

public class ProdutosRepository : BaseRepository<Produto>, IProdutosRepository
{
    public ProdutosRepository(AppDbContext dbContext) : base(dbContext) { }

    public async Task<IEnumerable<Produto>> GetProdutosByCategoria(int idCategoria)
    {
        var produtos = await GetAllAsync();

        return produtos.Where(p => p.CategoriaId == idCategoria);
    }
}
