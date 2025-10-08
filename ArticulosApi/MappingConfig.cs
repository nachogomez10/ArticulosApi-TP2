using AutoMapper;
using ArticulosApi.Models;
using ArticulosApi.Dto;

namespace ArticulosApi
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            // Mapeos entre entidades y DTOs
            CreateMap<Articulo, ArticuloDto>().ReverseMap();
        }
    }
}
