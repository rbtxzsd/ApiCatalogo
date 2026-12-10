using ApiCatalogo.Domain.Dtos;

namespace ApiCatalogo.App.Services;

public interface ICategoriasService
{
    Task<IEnumerable<CategoriaDto>> GetAllAsync();
    Task<CategoriaDto?> GetByIdAsync(int id);
    Task<CategoriaDto> CreateAsync(CategoriaDto categoria);
    Task<CategoriaDto?> UpdateAsync(int id, CategoriaDto categoria);
    Task<bool> DeleteAsync(int id);
}
