using AutoMapper;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class ProductAgeResolver : IValueResolver<Product, ProductProfileDto, string>
    {
        public string Resolve(Product source, ProductProfileDto dest, string destMember, ResolutionContext context)
        {
            var days = (DateTime.UtcNow - source.ReleaseDate).TotalDays;
            if (days < 30) return "New Release";
            if (days < 365) return $"{Math.Floor(days / 30)} months old";
            if (days < 1825) return $"{Math.Floor(days / 365)} years old";
            return "Classic";
        }
    }
}