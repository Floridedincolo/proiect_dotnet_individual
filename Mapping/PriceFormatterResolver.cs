using AutoMapper;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;
using System.Globalization;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class PriceFormatterResolver : IValueResolver<Product, ProductProfileDto, string>
    {
        public string Resolve(Product source, ProductProfileDto dest, string destMember, ResolutionContext context)
        {
            return source.Price.ToString("C2", CultureInfo.CurrentCulture);
        }
    }
}