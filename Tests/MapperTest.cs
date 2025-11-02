using System;
using AutoMapper;
using proiect_individual_lab_dotnet.Dtos;
using proiect_individual_lab_dotnet.Mapping;
using proiect_individual_lab_dotnet.Models;

public static class MapperTest
{
    public static void Run()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<AdvancedProductMappingProfile>();
        },loggerFactory:null);

        var mapper = config.CreateMapper();

        //  Cream o cerere de produs (input)
        var request = new CreateProductProfileRequest
        {
            Name = "Wireless Headphones",
            Brand = "Sony Electronics",
            SKU = "SONY-WH1000XM5",
            Category = ProductCategory.Electronics,
            Price = 1499.99m,
            ReleaseDate = DateTime.UtcNow.AddDays(-20),
            StockQuantity = 3,
            ImageUrl = "https://example.com/img.jpg"
        };

        // Mapăm la entitate Product
        var product = mapper.Map<Product>(request);

        // Mapăm entitatea la DTO final
        var dto = mapper.Map<ProductProfileDto>(product);

        // Afișăm rezultatul în consolă
        Console.WriteLine("AutoMapper Test for AdvancedProductMappingProfile:");
        Console.WriteLine($"Id: {dto.Id}");
        Console.WriteLine($"Name: {dto.Name}");
        Console.WriteLine($"Brand: {dto.Brand}");
        Console.WriteLine($"BrandInitials: {dto.BrandInitials}");
        Console.WriteLine($"Category: {dto.CategoryDisplayName}");
        Console.WriteLine($"FormattedPrice: {dto.FormattedPrice}");
        Console.WriteLine($"ProductAge: {dto.ProductAge}");
        Console.WriteLine($"AvailabilityStatus: {dto.AvailabilityStatus}");
        Console.WriteLine($"IsAvailable: {dto.IsAvailable}");
        Console.WriteLine($"ImageUrl: {dto.ImageUrl}");
    }
}