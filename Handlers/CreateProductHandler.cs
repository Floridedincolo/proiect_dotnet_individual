using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Dtos;
using proiect_individual_lab_dotnet.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace proiect_individual_lab_dotnet.Handlers
{
    public class CreateProductHandler
    {
        private readonly ILogger<CreateProductHandler> _logger;
        private readonly IMapper _mapper;

        // Simulare "bază de date"
        private static readonly List<Product> _products = new List<Product>();

        // Simulare cache
        private static readonly Dictionary<string, List<ProductProfileDto>> _cache = new Dictionary<string, List<ProductProfileDto>>();

        public CreateProductHandler(ILogger<CreateProductHandler> logger, IMapper mapper)
        {
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ProductProfileDto> HandleAsync(CreateProductProfileRequest request)
        {
            var operationId = Guid.NewGuid().ToString("N").Substring(0, 8);
            var totalStopwatch = Stopwatch.StartNew();
            var validationStopwatch = new Stopwatch();
            var dbStopwatch = new Stopwatch();

            _logger.LogInformation(LogEvents.ProductCreationStarted, "[{OperationId}] Starting product creation: {Name} ({Brand}) [{Category}] SKU: {SKU}",
                operationId, request.Name, request.Brand, request.Category, request.SKU);

            try
            {
                // VALIDATION
                validationStopwatch.Start();
                
                _logger.LogInformation(LogEvents.SKUValidationPerformed, "[{OperationId}] Performing SKU validation...", operationId);

                if (_products.Exists(p => p.SKU == request.SKU))
                {
                    validationStopwatch.Stop();
                    _logger.LogError(LogEvents.ProductValidationFailed, "[{OperationId}] SKU already exists: {SKU}", operationId, request.SKU);
                    throw new Exception($"SKU '{request.SKU}' already exists.");
                }

                _logger.LogInformation(LogEvents.StockValidationPerformed, "[{OperationId}] Stock validation: Quantity = {Stock}", operationId, request.StockQuantity);

                validationStopwatch.Stop();

                // MAP request -> Product
                _logger.LogInformation("[{OperationId}] Mapping CreateProductProfileRequest -> Product", operationId);
                var product = _mapper.Map<Product>(request);

                // DATABASE SIMULATION
                dbStopwatch.Start();
                _logger.LogInformation(LogEvents.DatabaseOperationStarted, "[{OperationId}] Saving product to database...", operationId);

                await Task.Delay(50); // simulare delay DB
                _products.Add(product);

                dbStopwatch.Stop();
                _logger.LogInformation(LogEvents.DatabaseOperationCompleted, "[{OperationId}] Database save completed.", operationId);

                // MAP Product -> DTO
                var dto = _mapper.Map<ProductProfileDto>(product);

                // CACHE SIMULATION
                _cache["all_products"] = _products.ConvertAll(p => _mapper.Map<ProductProfileDto>(p));
                _logger.LogInformation(LogEvents.CacheOperationPerformed, "[{OperationId}] Updated cache with key 'all_products'", operationId);

                totalStopwatch.Stop();

                // LOG METRICS
                var metrics = new ProductCreationMetrics
                {
                    OperationId = operationId,
                    ProductName = product.Name,
                    SKU = product.SKU,
                    Category = product.Category,
                    ValidationDuration = validationStopwatch.Elapsed,
                    DatabaseSaveDuration = dbStopwatch.Elapsed,
                    TotalDuration = totalStopwatch.Elapsed,
                    Success = true
                };

                _logger.LogInformation(LogEvents.ProductCreationCompleted,
                    "[{OperationId}] Product created successfully in {TotalMs} ms", operationId, totalStopwatch.ElapsedMilliseconds);

                return dto;
            }
            catch (Exception ex)
            {
                totalStopwatch.Stop();

                var metrics = new ProductCreationMetrics
                {
                    OperationId = operationId,
                    ProductName = request.Name,
                    SKU = request.SKU,
                    Category = request.Category,
                    ValidationDuration = validationStopwatch.Elapsed,
                    DatabaseSaveDuration = dbStopwatch.Elapsed,
                    TotalDuration = totalStopwatch.Elapsed,
                    Success = false,
                    ErrorReason = ex.Message
                };

                _logger.LogError(LogEvents.ProductCreationCompleted,
                    "[{OperationId}] Product creation failed after {TotalMs} ms: {Error}", operationId, totalStopwatch.ElapsedMilliseconds, ex.Message);

                throw;
            }
        }
    }
}
