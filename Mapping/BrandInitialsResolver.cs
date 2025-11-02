using AutoMapper;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class BrandInitialsResolver : IValueResolver<Product, ProductProfileDto, string>
    {
        public string Resolve(Product source, ProductProfileDto dest, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source.Brand)) return "?";
            var words = source.Brand.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length == 1 ? words[0][0].ToString().ToUpper()
                : $"{words[0][0]}{words[^1][0]}".ToUpper();
        }
    }
}