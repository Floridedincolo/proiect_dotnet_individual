namespace proiect_individual;
using AutoMapper;
public class BrandInitialsResolver : IValueResolver<Product, ProductProfileDto, string>
{
    public string Resolve(Product source, ProductProfileDto destination, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrWhiteSpace(source.Brand)) return "?";

        var words = source.Brand.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 1)
            return words[0][0].ToString().ToUpper();

        return $"{words.First()[0]}{words.Last()[0]}".ToUpper();
    }
}
