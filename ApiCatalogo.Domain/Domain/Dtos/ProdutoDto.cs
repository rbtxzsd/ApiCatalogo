namespace ApiCatalogo.Domain.Dtos;

public record ProdutoDto(int ProdutoId, string NomeProduto, string ImagemUrlProduto, int CategoriaId);
