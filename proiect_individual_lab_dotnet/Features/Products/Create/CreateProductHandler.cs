using AutoMapper;
using Microsoft.Extensions.Logging;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Dtos;
using proiect_individual_lab_dotnet.Logging;
using proiect_individual_lab_dotnet.Models;
using System.Diagnostics;
using FluentValidation;
using proiect_individual_lab_dotnet.Mapping;

namespace proiect_individual_lab_dotnet.Features.Products.Create;

public class CreateProductHandler
{
    private readonly ILogger<CreateProductHandler> _logger;
    private readonly IMapper _mapper;
    private readonly ApplicationContext _context;
    private readonly IValidator<CreateProductRequest> _validator;

    public CreateProductHandler(
        ILogger<CreateProductHandler> logger,
        ApplicationContext context,
        IValidator<CreateProductRequest> validator,
        ILoggerFactory loggerFactory) // loggerFactory pentru Mapper
    {
        _logger = logger;
        _context = context;
        _validator = validator;

        // Configurare AutoMapper cu loggerFactory
        
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ProductMappingProfile>();
            cfg.AddProfile<AdvancedProductMappingProfile>();
        }, loggerFactory);

        _mapper = config.CreateMapper();
    }

    public async Task<ProductProfileDto> HandleAsync(CreateProductRequest request)
    {
        var metrics = new ProductCreationMetrics
        {
            OperationId = Guid.NewGuid().ToString(),
            ProductName = request.Name,
            SKU = request.SKU,
            Category = request.Category
        };

        var stopwatchTotal = Stopwatch.StartNew();
        var stopwatchValidation = new Stopwatch();
        var stopwatchDb = new Stopwatch();

        try
        {
            _logger.LogInformation("Product creation started {@Metrics}", metrics);

            // --- Validation timing ---
            stopwatchValidation.Start();
            var validationResult = await _validator.ValidateAsync(request);
            stopwatchValidation.Stop();
            metrics.ValidationDuration = stopwatchValidation.Elapsed;

            if (!validationResult.IsValid)
            {
                metrics.Success = false;
                metrics.ErrorReason = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                _logger.LogWarning("Product validation failed {@Metrics}", metrics);
                throw new ValidationException(validationResult.Errors);
            }

            // --- Mapping request -> entity ---
            var product = _mapper.Map<Product>(request);

            // --- Database save timing ---
            stopwatchDb.Start();
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            stopwatchDb.Stop();
            metrics.DatabaseSaveDuration = stopwatchDb.Elapsed;

            // --- Mapping entity -> DTO folosind AdvancedProductMappingProfile ---
            var dto = _mapper.Map<ProductProfileDto>(product);

            metrics.TotalDuration = stopwatchTotal.Elapsed;
            metrics.Success = true;

            _logger.LogInformation("Product created successfully {@Metrics}", metrics);

            return dto;
        }
        catch (Exception ex)
        {
            stopwatchTotal.Stop();
            metrics.TotalDuration = stopwatchTotal.Elapsed;
            metrics.Success = false;
            metrics.ErrorReason ??= ex.Message;

            _logger.LogError(ex, "Product creation failed {@Metrics}", metrics);
            throw;
        }
    }
}
