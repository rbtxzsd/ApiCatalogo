using ApiCatalogo.Domain.Entities;
using ApiCatalogo.Domain.Interfaces.Repository;
using ApiCatalogo.Repository.Database.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace ApiCatalogo.Repository.Repositories;

public class CategoriasRepository : BaseRepository<Categoria>, ICategoriasRepository
{
    public CategoriasRepository(AppDbContext dbContext) : base(dbContext) { }
    public async Task<Categoria?> GetCategoriaByName(string name)
    {
        var categorias = await GetAllAsync();
        
        if (categorias == null)
        {
            throw new Exception("Nenhuma categoria encontrada");
        }

        return categorias.FirstOrDefault(n => n.NomeCategoria == name);
    }
}
