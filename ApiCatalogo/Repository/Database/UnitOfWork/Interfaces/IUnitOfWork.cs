using ApiCatalogo.Domain.Interfaces.Repository;

namespace ApiCatalogo.Repository.Database.UnitOfWork.Interfaces;

public interface IUnitOfWork
{
    IProdutosRepository ProdutosRepository { get; }
    ICategoriasRepository CategoriaRepository { get; }
    public void Commit();
    public void Dispose();
    public void Transaction();
    public void Rollback(); 
}
