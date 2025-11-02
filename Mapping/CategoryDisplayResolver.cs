using AutoMapper;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;

namespace proiect_individual_lab_dotnet.Mapping
{
    public class CategoryDisplayResolver : IValueResolver<Product, ProductProfileDto, string>
    {
        public string Resolve(Product source, ProductProfileDto dest, string destMember, ResolutionContext context)
        {
            return source.Category switch
            {
                ProductCategory.Electronics => "Electronics & Technology",
                ProductCategory.Clothing => "Clothing & Fashion",
                ProductCategory.Books => "Books & Media",
                ProductCategory.Home => "Home & Garden",
                _ => "Uncategorized"
            };
        }
    }
}