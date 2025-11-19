using AutoMapper;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class AvailabilityStatusResolver : IValueResolver<Product, ProductProfileDto, string>
    {
        public string Resolve(Product source, ProductProfileDto dest, string destMember, ResolutionContext context)
        {
            if (!source.IsAvailable) return "Out of Stock";
            if (source.StockQuantity == 0) return "Unavailable";
            if (source.StockQuantity == 1) return "Last Item";
            if (source.StockQuantity <= 5) return "Limited Stock";
            return "In Stock";
        }
    }
}