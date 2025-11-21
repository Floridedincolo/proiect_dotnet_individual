using proiect_individual_lab_dotnet.Models;

public record CreateProductRequest(
    string Name,
    string Brand,
    string SKU,
    ProductCategory Category,
    decimal Price,
    DateTime ReleaseDate,
    int StockQuantity,
    string? ImageUrl
);