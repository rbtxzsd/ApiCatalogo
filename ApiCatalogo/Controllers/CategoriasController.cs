using ApiCatalogo.App.Services;
using ApiCatalogo.Domain.Dtos;
using ApiCatalogo.Shared.Extensions.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ApiCatalogo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController(ICategoriasService categoriasService) : ControllerBase
{
    [HttpGet]
    [ServiceFilter(typeof(ApiLoggingFilter))]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetCategorias()
    {
        var categorias = await categoriasService.GetAllAsync();
        return Ok(categorias);
    }

    [HttpGet("searchFor/{id}")]
    public async Task<ActionResult<CategoriaDto>> GetCategoriaById(int id)
    {
        var categoria = await categoriasService.GetByIdAsync(id);
        return categoria is null
            ? NotFound("Categoria não encontrada.")
            : Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> CreateCategoria([FromBody] CategoriaDto categoria)
    {
        var created = await categoriasService.CreateAsync(categoria);
        return CreatedAtAction(nameof(GetCategoriaById), new { id = created.CategoriaId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CategoriaDto>> UpdateCategoria(int id, [FromBody] CategoriaDto categoria)
    {
        var updated = await categoriasService.UpdateAsync(id, categoria);
        return updated is null ? NotFound("Categoria não encontrada.") : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var deleted = await categoriasService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound("Categoria não encontrada.");
    }
}
