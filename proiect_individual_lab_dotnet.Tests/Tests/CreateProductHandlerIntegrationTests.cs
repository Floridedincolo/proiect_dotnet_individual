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
using System.Threading.Tasks;
using proiect_individual_lab_dotnet.Mapping;

public class CreateProductHandlerIntegrationTests : IDisposable
{
    private readonly ApplicationContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly Mock<ILogger<CreateProductHandler>> _loggerMock;

    public CreateProductHandlerIntegrationTests()
    {
        // In-memory database unic
        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationContext(options);
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        // AutoMapper config

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ProductMappingProfile>();
            cfg.AddProfile<AdvancedProductMappingProfile>();
        },loggerFactory);
        _mapper = config.CreateMapper();

        // Memory cache
        _cache = new MemoryCache(new MemoryCacheOptions());

        // Logger mock
        _loggerMock = new Mock<ILogger<CreateProductHandler>>();
    }

    [Fact]
public async Task Handle_ValidElectronicsProductRequest_CreatesProductWithCorrectMappings()
{
    // Arrangevar
    var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
    var validator = new CreateProductValidator(_context, Mock.Of<ILogger<CreateProductValidator>>());
    var handler = new CreateProductHandler(_loggerMock.Object, _context, validator,loggerFactory);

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

    // Verify result type
    Assert.IsType<ProductProfileDto>(result);

    // CategoryDisplayName (resolver)
    Assert.Equal("Electronics & Technology", result.CategoryDisplayName);

    // BrandInitials for two-word brand
    Assert.Equal("AI", result.BrandInitials);

    // ProductAge calculation (approximate, allow 1 year difference)
    var expectedAge = (DateTime.UtcNow - request.ReleaseDate).Days / 365;
    var actualAge = int.Parse(result.ProductAge.Split(' ')[0]);
    Assert.InRange(actualAge, expectedAge, expectedAge + 1);

    // FormattedPrice starts with currency symbol (current culture)
    var currencySymbol = CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol;
    Assert.EndsWith(currencySymbol, result.FormattedPrice.Trim());

    // AvailabilityStatus based on stock
    Assert.Equal("Limited Stock", result.AvailabilityStatus);

    // Logger called for ProductCreationStarted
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

        var validator = new CreateProductValidator(_context, Mock.Of<ILogger<CreateProductValidator>>());
        var handler = new CreateProductHandler(_loggerMock.Object, _context, validator, LoggerFactory.Create(builder => builder.AddConsole()));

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

        Assert.Contains("SKU must be unique", ex.Message);

        // verify log for ProductValidationFailed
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
        var validator = new CreateProductValidator(_context, Mock.Of<ILogger<CreateProductValidator>>());
        var handler = new CreateProductHandler(_loggerMock.Object, _context, validator, LoggerFactory.Create(builder => builder.AddConsole()));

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

        // Category display
        Assert.Equal("Home & Garden", result.CategoryDisplayName);

        // Price discounted 10%
        var expectedPrice = request.Price * 0.9m;
        var formattedExpected = expectedPrice.ToString("C2", CultureInfo.CurrentCulture);
        Assert.Equal(formattedExpected, result.FormattedPrice);

        // ImageUrl is null due to Home category filtering
        Assert.Null(result.ImageUrl);
    }


    public void Dispose()
    {
        _context.Dispose();
        _cache.Dispose();
    }
}
