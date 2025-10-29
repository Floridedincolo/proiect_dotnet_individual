namespace proiect_individual;
using AutoMapper;
public class ProductAgeResolver : IValueResolver<Product, ProductProfileDto, string>
{
    public string Resolve(Product source, ProductProfileDto destination, string destMember, ResolutionContext context)
    {
        var daysOld = (DateTime.UtcNow - source.ReleaseDate).TotalDays;

        if (daysOld < 30) return "New Release";
        if (daysOld < 365) return $"{(int)(daysOld / 30)} months old";
        if (daysOld < 1825) return $"{(int)(daysOld / 365)} years old";
        if (Math.Abs(daysOld - 1825) < 1) return "Classic";

        return "Legacy Product";
    }
}
