using AutoMapper;
using ApiCatalogo.Domain.Entities;

namespace ApiCatalogo.Domain.Dtos.Mappings;

public class DomainDtoMappingProfile : Profile
{
    public DomainDtoMappingProfile()
    {
        CreateMap<Categoria, CategoriaDto>().ReverseMap();
        CreateMap<Produto, ProdutoDto>().ReverseMap();
    }
}
