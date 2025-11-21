using AutoMapper;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;
using System;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class AdvancedProductMappingProfile : Profile
    {
        public AdvancedProductMappingProfile()
        {
            // Mapping CreateProductRequest -> Product cu reguli avansate
            CreateMap<CreateProductRequest, Product>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.StockQuantity > 0))
                .ForMember(dest => dest.Price, opt =>
                    opt.MapFrom(src => src.Category == ProductCategory.Home ? src.Price * 0.90m : src.Price))
                .ForMember(dest => dest.ImageUrl, opt =>
                    opt.MapFrom(src => src.Category == ProductCategory.Home ? null : src.ImageUrl))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // Mapping Product -> ProductProfileDto cu custom resolvers
            CreateMap<Product, ProductProfileDto>()
                .ForMember(dest => dest.CategoryDisplayName, opt => opt.MapFrom<CategoryDisplayResolver>())
                .ForMember(dest => dest.FormattedPrice, opt => opt.MapFrom<PriceFormatterResolver>())
                .ForMember(dest => dest.ProductAge, opt => opt.MapFrom<ProductAgeResolver>())
                .ForMember(dest => dest.BrandInitials, opt => opt.MapFrom<BrandInitialsResolver>())
                .ForMember(dest => dest.AvailabilityStatus, opt => opt.MapFrom<AvailabilityStatusResolver>());
        }
    }
}