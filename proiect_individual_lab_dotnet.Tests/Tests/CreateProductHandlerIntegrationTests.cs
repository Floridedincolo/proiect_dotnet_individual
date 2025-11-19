
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using proiect_individual_lab_dotnet.Dtos;
using proiect_individual_lab_dotnet.Handlers;
using proiect_individual_lab_dotnet.Logging;
using proiect_individual_lab_dotnet.Mapping;
using proiect_individual_lab_dotnet.Models;
using System;
using System.Threading.Tasks;
using Xunit;

namespace proiect_individual_lab_dotnet.Tests
{
    public class CreateProductHandlerIntegrationTests : IDisposable
    {
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<CreateProductHandler>> _mockLogger;
        private readonly CreateProductHandler _handler;

        public CreateProductHandlerIntegrationTests()
        {
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ProductMappingProfile>();
                cfg.AddProfile<AdvancedProductMappingProfile>();
            }, loggerFactory: NullLoggerFactory.Instance);


            _mapper = mapperConfig.CreateMapper();
            _mockLogger = new Mock<ILogger<CreateProductHandler>>();
            _handler = new CreateProductHandler(_mockLogger.Object, _mapper);
        }

        public void Dispose()
        {
        }

        [Fact]
        public async Task Handle_ValidElectronicsProductRequest_CreatesProductWithCorrectMappings()
        {
            // Arrange
            var request = new CreateProductProfileRequest
            {
                Name = "Smart Tech Widget",
                Brand = "Future Gadgets",
                SKU = "FG-STW-001",
                Category = ProductCategory.Electronics,
                Price = 129.99m,
                ReleaseDate = DateTime.UtcNow.AddYears(-1),
                StockQuantity = 50,
                ImageUrl = "http://example.com/image.png"
            };

            // Act
            var result = await _handler.HandleAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Electronics & Technology", result.CategoryDisplayName);
            Assert.Equal("FG", result.BrandInitials);
            Assert.Contains("1 years old", result.ProductAge);
            Assert.EndsWith("RON", result.FormattedPrice.Trim());
            Assert.Equal("In Stock", result.AvailabilityStatus);

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Information,
                    LogEvents.ProductCreationStarted,
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Starting product creation")),
                    null,
                    It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)),
                Times.Once);
        }

        [Fact]
        public async Task Handle_DuplicateSKU_ThrowsExceptionWithLogging()
        {
            // Arrange
            var existingRequest = new CreateProductProfileRequest { SKU = "DUPE-SKU-001", Name = "Original", Brand = "Brand", Category = ProductCategory.Books, Price = 10 };
            await _handler.HandleAsync(existingRequest); // Create the first product

            var duplicateRequest = new CreateProductProfileRequest { SKU = "DUPE-SKU-001", Name = "Duplicate", Brand = "Brand", Category = ProductCategory.Books, Price = 20 };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _handler.HandleAsync(duplicateRequest));
            
            Assert.Contains("already exists", exception.Message);

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    LogEvents.ProductValidationFailed,
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("SKU already exists")),
                    null,
                    It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)),
                Times.Once);
        }

        [Fact]
        public async Task Handle_HomeProductRequest_AppliesDiscountAndConditionalMapping()
        {
            // Arrange
            var request = new CreateProductProfileRequest
            {
                Name = "Cozy Home Blanket",
                Brand = "Comfort Living",
                SKU = "CL-CHB-001",
                Category = ProductCategory.Home,
                Price = 100.00m,
                ReleaseDate = DateTime.UtcNow.AddMonths(-6),
                StockQuantity = 100,
                ImageUrl = "http://example.com/image.png"
            };

            // Act
            var result = await _handler.HandleAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Home & Garden", result.CategoryDisplayName);
            Assert.Equal(90.00m, result.Price); // 10% discount from 100
            Assert.Null(result.ImageUrl); // ImageUrl should be filtered out
        }
    }
}
