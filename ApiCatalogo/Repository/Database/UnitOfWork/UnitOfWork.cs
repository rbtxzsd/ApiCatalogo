using ApiCatalogo.Domain.Interfaces.Repository;
using ApiCatalogo.Repository.Database.Context;
using ApiCatalogo.Repository.Repositories;
using ApiCatalogo.Repository.Database.UnitOfWork.Interfaces;

namespace ApiCatalogo.Repository.Database.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private IProdutosRepository _produtosRepository;

    private ICategoriasRepository _categoriaRepository;

    public AppDbContext DbContext;

    public UnitOfWork(AppDbContext dbContext)
    {
        DbContext = dbContext;
    }

    public IProdutosRepository ProdutosRepository
    {
        get
        {
            return _produtosRepository = _produtosRepository ?? new ProdutosRepository(DbContext);
        }
    }

    public ICategoriasRepository CategoriaRepository
    {
        get
        {
            return _categoriaRepository = _categoriaRepository ?? new CategoriasRepository(DbContext);
        }
    }

    public void Commit()
    {
        DbContext.SaveChanges();
    }

    public void Rollback()
    {
        throw new NotImplementedException();
    }
    public void Dispose()
    {
        DbContext.Dispose();
    }

    public void Transaction()
    {
        throw new NotImplementedException();
    }
}
