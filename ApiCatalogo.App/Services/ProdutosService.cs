using ApiCatalogo.App.Persistence;
using ApiCatalogo.Domain.Dtos;
using ApiCatalogo.Domain.Entities;
using AutoMapper;

namespace ApiCatalogo.App.Services;

public class ProdutosService(IUnitOfWork unitOfWork, IMapper mapper) : IProdutosService
{
    public async Task<IEnumerable<ProdutoDto>> GetAllAsync()
    {
        var produtos = await unitOfWork.ProdutosRepository.GetAllAsync();
        return mapper.Map<IEnumerable<ProdutoDto>>(produtos);
    }

    public async Task<ProdutoDto?> GetByIdAsync(int id)
    {
        var produto = await unitOfWork.ProdutosRepository.GetAsync(p => p.ProdutoId == id);
        return produto is null ? null : mapper.Map<ProdutoDto>(produto);
    }

    public async Task<ProdutoDto> CreateAsync(ProdutoDto produto)
    {
        var entity = mapper.Map<Produto>(produto);
        var created = await unitOfWork.ProdutosRepository.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return mapper.Map<ProdutoDto>(created);
    }

    public async Task<ProdutoDto?> UpdateAsync(int id, ProdutoDto produto)
    {
        var entity = await unitOfWork.ProdutosRepository.GetAsync(p => p.ProdutoId == id);
        if (entity is null)
        {
            return null;
        }

        mapper.Map(produto, entity);
        entity.ProdutoId = id;
        var updated = await unitOfWork.ProdutosRepository.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return mapper.Map<ProdutoDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await unitOfWork.ProdutosRepository.GetAsync(p => p.ProdutoId == id);
        if (entity is null)
        {
            return false;
        }

        var deleted = await unitOfWork.ProdutosRepository.DeleteAsync(entity);
        if (deleted)
        {
            await unitOfWork.SaveChangesAsync();
        }

        return deleted;
    }
}
