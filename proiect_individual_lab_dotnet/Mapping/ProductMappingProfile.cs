
using AutoMapper;
using proiect_individual_lab_dotnet.Dtos;
using proiect_individual_lab_dotnet.Models;
using System;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            // Mapare de la DTO-ul de creare la modelul de domeniu Product
            CreateMap<CreateProductProfileRequest, Product>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.StockQuantity > 0))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore()); // UpdatedAt este null la creare
        }
    }
}
