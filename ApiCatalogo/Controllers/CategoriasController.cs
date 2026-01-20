using ApiCatalogo.Domain.Entities;
using ApiCatalogo.Repository.Database.UnitOfWork.Interfaces;
using ApiCatalogo.Shared.Extensions.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ApiCatalogo.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class CategoriasController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriasController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }


    [HttpGet]
    [ServiceFilter(typeof(ApiLoggingFilter))]
    public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
    {
        var result = await _unitOfWork.CategoriaRepository.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("searchFor/{id}")]
    public async Task<ActionResult<Categoria>> GetCategorias(int id)
    {
        var result = await _unitOfWork.CategoriaRepository.GetAsync(i => i.CategoriaId == id);

        if (result is null)
        {
            return NotFound("Categoria não encontrada. ");
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult> CreateCategoria([FromBody] Categoria categoria)
    {
        var result = await _unitOfWork.CategoriaRepository.AddAsync(categoria);
        _unitOfWork.Commit();
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCategoria(Categoria categoria)
    {
        var result = await _unitOfWork.CategoriaRepository.UpdateAsync(categoria);
        _unitOfWork.Commit();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategoria(int id)
    {
        try
        {
            var categorias = await _unitOfWork.CategoriaRepository.GetAllAsync();

            var result = categorias.FirstOrDefault(i => i.CategoriaId == id);

            await _unitOfWork.CategoriaRepository.DeleteAsync(result);
            _unitOfWork.Commit();

            return NoContent();
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao deletar categoria.", ex);
        }

    }

}
