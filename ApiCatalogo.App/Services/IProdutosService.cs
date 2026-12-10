using ApiCatalogo.Domain.Dtos;

namespace ApiCatalogo.App.Services;

public interface IProdutosService
{
    Task<IEnumerable<ProdutoDto>> GetAllAsync();
    Task<ProdutoDto?> GetByIdAsync(int id);
    Task<ProdutoDto> CreateAsync(ProdutoDto produto);
    Task<ProdutoDto?> UpdateAsync(int id, ProdutoDto produto);
    Task<bool> DeleteAsync(int id);
}
