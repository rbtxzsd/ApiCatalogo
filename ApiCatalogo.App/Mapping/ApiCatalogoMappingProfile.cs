using ApiCatalogo.Domain.Dtos;
using ApiCatalogo.Domain.Entities;
using AutoMapper;

namespace ApiCatalogo.App.Mapping;

public class ApiCatalogoMappingProfile : Profile
{
    public ApiCatalogoMappingProfile()
    {
        CreateMap<Categoria, CategoriaDto>()
            .ForCtorParam(nameof(CategoriaDto.Nome), options => options.MapFrom(source => source.NomeCategoria))
            .ForCtorParam(nameof(CategoriaDto.ImagemUrl), options => options.MapFrom(source => source.ImagemUrlCategoria));
        CreateMap<CategoriaDto, Categoria>()
            .ForMember(destination => destination.NomeCategoria, options => options.MapFrom(source => source.Nome))
            .ForMember(destination => destination.ImagemUrlCategoria, options => options.MapFrom(source => source.ImagemUrl));
        CreateMap<Produto, ProdutoDto>().ReverseMap();
    }
}
