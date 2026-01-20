using ApiCatalogo.Domain.Entities;
using ApiCatalogo.Domain.Interfaces.Repository;
using ApiCatalogo.Repository.Database.UnitOfWork.Interfaces;
using ApiCatalogo.Shared.Extensions.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ApiCatalogo.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProdutosController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ProdutosController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork; 
    }

    [HttpGet]
    [ServiceFilter(typeof(ApiLoggingFilter))]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
    {
        var produtos = await _unitOfWork.ProdutosRepository.GetAllAsync();

        if (produtos == null || !produtos.Any())
            return NotFound();

        return Ok(produtos);
    }

    [HttpGet("searchFor/{id}")]
    public async Task<ActionResult<Produto>> GetProdutos(int id)
    {
        try
        {
            var produto = await _unitOfWork.ProdutosRepository.GetAsync(p => p.ProdutoId == id);
            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }
        catch
        {
            return NotFound("Produto não encontrado.");
        }
    }

    [HttpPost]
    public async Task<ActionResult> CreateProduto([FromBody] Produto produto)
    {
        var result = await _unitOfWork.ProdutosRepository.AddAsync(produto);
        _unitOfWork.Commit();
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateProduto(Produto produto)
    {
        var updated = await _unitOfWork.ProdutosRepository.UpdateAsync(produto);
        _unitOfWork.Commit();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduto(int id)
    {
        var produto = await _unitOfWork.ProdutosRepository.GetAsync(p => p.ProdutoId == id);
        if (produto == null)
            return BadRequest("Produto não encontrado");

        var removed = await _unitOfWork.ProdutosRepository.DeleteAsync(produto);
        _unitOfWork.Commit();
        if (!removed)
            return BadRequest("Falha ao remover o produto");

        return NoContent();
    }
}
