using ApiCatalogo.Domain.Entities;
namespace ApiCatalogo.Domain.Dtos.Mappings;

public static class CategoriaDtoMappings
{
    public static CategoriaDto? ToCategoriaDto(this Categoria categoria)
    {
        return new CategoriaDto(categoria.CategoriaId, categoria.NomeCategoria, categoria.ImagemUrlCategoria);
    }

    public static Categoria ToCategoria(this CategoriaDto categoriaDto)
    {
        return new Categoria()
        {
            CategoriaId = categoriaDto.CategoriaId,
            NomeCategoria = categoriaDto.Nome,
            ImagemUrlCategoria = categoriaDto.ImagemUrl
        };
    }
}
