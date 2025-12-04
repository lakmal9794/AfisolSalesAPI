using AutoMapper;
using AfisolSales.Models;
using AfisolSales.Dtos;

namespace AfisolSales.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity → DTO
            CreateMap<Sales, SalesDto>();
            CreateMap<SalesLine, SalesLineDto>();

            // DTO → Entity
            CreateMap<CreateSalesDto, Sales>();
            CreateMap<CreateSalesLineDto, SalesLine>();
        }
    }
}
