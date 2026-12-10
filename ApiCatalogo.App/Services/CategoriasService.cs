using ApiCatalogo.App.Persistence;
using ApiCatalogo.Domain.Dtos;
using ApiCatalogo.Domain.Entities;
using AutoMapper;

namespace ApiCatalogo.App.Services;

public class CategoriasService(IUnitOfWork unitOfWork, IMapper mapper) : ICategoriasService
{
    public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
    {
        var categorias = await unitOfWork.CategoriasRepository.GetAllAsync();
        return mapper.Map<IEnumerable<CategoriaDto>>(categorias);
    }

    public async Task<CategoriaDto?> GetByIdAsync(int id)
    {
        var categoria = await unitOfWork.CategoriasRepository.GetAsync(c => c.CategoriaId == id);
        return categoria is null ? null : mapper.Map<CategoriaDto>(categoria);
    }

    public async Task<CategoriaDto> CreateAsync(CategoriaDto categoria)
    {
        var entity = mapper.Map<Categoria>(categoria);
        var created = await unitOfWork.CategoriasRepository.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return mapper.Map<CategoriaDto>(created);
    }

    public async Task<CategoriaDto?> UpdateAsync(int id, CategoriaDto categoria)
    {
        var entity = await unitOfWork.CategoriasRepository.GetAsync(c => c.CategoriaId == id);
        if (entity is null)
        {
            return null;
        }

        mapper.Map(categoria, entity);
        entity.CategoriaId = id;
        var updated = await unitOfWork.CategoriasRepository.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return mapper.Map<CategoriaDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await unitOfWork.CategoriasRepository.GetAsync(c => c.CategoriaId == id);
        if (entity is null)
        {
            return false;
        }

        var deleted = await unitOfWork.CategoriasRepository.DeleteAsync(entity);
        if (deleted)
        {
            await unitOfWork.SaveChangesAsync();
        }

        return deleted;
    }
}
