using System;
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Features.Products.Create;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;
using Xunit;
using Moq;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using proiect_individual_lab_dotnet.Mapping;

public class CreateProductHandlerIntegrationTests : IDisposable
{
    private readonly ApplicationContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly Mock<ILogger<CreateProductHandler>> _loggerMock;
    private readonly ILoggerFactory _loggerFactory;

    public CreateProductHandlerIntegrationTests()
    {
        // --- In-memory database ---
        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationContext(options);

        // --- Logger factory ---
        _loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        // --- AutoMapper ---
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ProductMappingProfile>();
            cfg.AddProfile<AdvancedProductMappingProfile>();
        }, _loggerFactory);
        _mapper = config.CreateMapper();

        // --- Memory cache ---
        _cache = new MemoryCache(new MemoryCacheOptions());

        // --- Logger mock ---
        _loggerMock = new Mock<ILogger<CreateProductHandler>>();
    }

    private CreateProductHandler CreateHandler()
    {
        var validator = new CreateProductValidator(_context, Mock.Of<ILogger<CreateProductValidator>>());
        return new CreateProductHandler(_loggerMock.Object, _context, validator, _loggerFactory);
    }

    [Fact]
    public async Task Handle_ValidElectronicsProductRequest_CreatesProductWithCorrectMappings()
    {
        // Arrange
        var handler = CreateHandler();
        var request = new CreateProductRequest(
            Name: "Apple MacBook Pro",
            Brand: "Apple Inc",
            SKU: "MACB77743",
            Category: ProductCategory.Electronics,
            Price: 2499.99m,
            ReleaseDate: DateTime.UtcNow.AddYears(-1),
            StockQuantity: 5,
            ImageUrl: "https://example.com/macbook.jpg"
        );

        // Act
        var result = await handler.HandleAsync(request);

        // Assert
        Assert.IsType<ProductProfileDto>(result);
        Assert.Equal("Electronics & Technology", result.CategoryDisplayName);
        Assert.Equal("AI", result.BrandInitials);

        var expectedAge = (DateTime.UtcNow - request.ReleaseDate).Days / 365;
        var actualAge = int.Parse(result.ProductAge.Split(' ')[0]);
        Assert.InRange(actualAge, expectedAge, expectedAge + 1);

        var currencySymbol = CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol;
        Assert.EndsWith(currencySymbol, result.FormattedPrice.Trim());

        Assert.Equal("Limited Stock", result.AvailabilityStatus);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Product creation started")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateSKU_ThrowsValidationExceptionWithLogging()
    {
        // Arrange
        var existingProduct = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Existing Laptop",
            Brand = "TechBrand",
            SKU = "DUPSKU123",
            Category = ProductCategory.Electronics,
            Price = 1500m,
            ReleaseDate = DateTime.UtcNow.AddMonths(-6),
            StockQuantity = 10,
            CreatedAt = DateTime.UtcNow,
            IsAvailable = true
        };
        _context.Products.Add(existingProduct);
        await _context.SaveChangesAsync();

        var handler = CreateHandler();
        var request = new CreateProductRequest(
            Name: "New Laptop",
            Brand: "TechBrand",
            SKU: "DUPSKU123", // same SKU
            Category: ProductCategory.Electronics,
            Price: 2000m,
            ReleaseDate: DateTime.UtcNow,
            StockQuantity: 5,
            ImageUrl: "https://example.com/laptop.jpg"
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ValidationException>(() => handler.HandleAsync(request));
        Assert.Contains("SKU must be unique", ex.Errors.Select(e => e.ErrorMessage).First());

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Product validation failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_HomeProductRequest_AppliesDiscountAndConditionalMapping()
    {
        // Arrange
        var handler = CreateHandler();
        var request = new CreateProductRequest(
            Name: "Coffee Table",
            Brand: "HomeBrand",
            SKU: "HOME123456",
            Category: ProductCategory.Home,
            Price: 200m,
            ReleaseDate: DateTime.UtcNow.AddMonths(-3),
            StockQuantity: 3,
            ImageUrl: "https://example.com/table.jpg"
        );

        // Act
        var result = await handler.HandleAsync(request);

        // Assert
        Assert.IsType<ProductProfileDto>(result);
        Assert.Equal("Home & Garden", result.CategoryDisplayName);

        var expectedPrice = request.Price * 0.9m;
        var formattedExpected = expectedPrice.ToString("C2", CultureInfo.CurrentCulture);
        Assert.Equal(formattedExpected, result.FormattedPrice);

        Assert.Null(result.ImageUrl);
    }

    public void Dispose()
    {
        _context.Dispose();
        _cache.Dispose();
    }
}
