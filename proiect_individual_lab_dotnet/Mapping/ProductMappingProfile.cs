using AutoMapper;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;
using System;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            // Mapping simplu CreateProductRequest -> Product
            CreateMap<CreateProductRequest, Product>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.StockQuantity > 0))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // Poate include mappinguri suplimentare pentru update-uri sau alte DTO-uri
        }
    }
}