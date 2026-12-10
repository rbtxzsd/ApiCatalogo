using ApiCatalogo.App.Services;
using ApiCatalogo.Domain.Dtos;
using ApiCatalogo.Shared.Extensions.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ApiCatalogo.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProdutosController(IProdutosService produtosService) : ControllerBase
{

    [HttpGet]
    [ServiceFilter(typeof(ApiLoggingFilter))]
    public async Task<ActionResult<IEnumerable<ProdutoDto>>> GetProdutos()
    {
        var produtos = await produtosService.GetAllAsync();
        return Ok(produtos);
    }

    [HttpGet("searchFor/{id}")]
    public async Task<ActionResult<ProdutoDto>> GetProdutoById(int id)
    {
        var produto = await produtosService.GetByIdAsync(id);
        return produto is null
            ? NotFound("Produto não encontrado.")
            : Ok(produto);
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoDto>> CreateProduto([FromBody] ProdutoDto produto)
    {
        var created = await produtosService.CreateAsync(produto);
        return CreatedAtAction(nameof(GetProdutoById), new { id = created.ProdutoId }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProdutoDto>> UpdateProduto(int id, [FromBody] ProdutoDto produto)
    {
        var updated = await produtosService.UpdateAsync(id, produto);
        return updated is null ? NotFound("Produto não encontrado.") : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduto(int id)
    {
        var deleted = await produtosService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound("Produto não encontrado.");
    }
}
