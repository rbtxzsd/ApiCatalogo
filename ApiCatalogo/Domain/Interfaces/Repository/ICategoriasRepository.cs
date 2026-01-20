using ApiCatalogo.Domain.Entities;

namespace ApiCatalogo.Domain.Interfaces.Repository;

public interface ICategoriasRepository : IRepository<Categoria>
{
    public Task<Categoria> GetCategoriaByName(string name);
}
