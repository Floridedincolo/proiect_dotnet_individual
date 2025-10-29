namespace proiect_individual;
using AutoMapper;
public class PriceFormatterResolver : IValueResolver<Product, ProductProfileDto, string>
{
    public string Resolve(Product source, ProductProfileDto destination, string destMember, ResolutionContext context)
        => source.Price.ToString("C2"); // formatează ca monedă (ex: $99.99)
}
