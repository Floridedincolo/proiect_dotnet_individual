
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using proiect_individual_lab_dotnet.Dtos;
using proiect_individual_lab_dotnet.Handlers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createHandler;
    private readonly ILogger<ProductsController> _logger;
    private readonly IMemoryCache _cache;
    private readonly IValidator<CreateProductProfileRequest> _validator;

    // Păstrează direct DTO-urile
    private static readonly List<ProductProfileDto> _products = new();

    public ProductsController(
        CreateProductHandler createHandler,
        ILogger<ProductsController> logger,
        IMemoryCache cache,
        IValidator<CreateProductProfileRequest> validator)
    {
        _createHandler = createHandler;
        _logger = logger;
        _cache = cache;
        _validator = validator;
    }

    [HttpPost]
    public async Task<ActionResult<ProductProfileDto>> Create([FromBody] CreateProductProfileRequest request)
    {
        var correlationId = HttpContext.Items["CorrelationId"]?.ToString() ?? "N/A";

        _logger.LogInformation("[{CorrelationId}] Starting product creation: {Name} ({Brand}) [{Category}] SKU: {SKU}",
            correlationId, request.Name, request.Brand, request.Category, request.SKU);

        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("[{CorrelationId}] Validation failed for product {SKU}: {Errors}", correlationId, request.SKU, validationResult.Errors);
            return BadRequest(validationResult.Errors);
        }

        try
        {
            // Handler returnează DTO
            var productDto = await _createHandler.HandleAsync(request);

            // Adaugă DTO-ul direct
            _products.Add(productDto);

            // Cachează lista DTO-urilor
            _cache.Set("all_products", _products, TimeSpan.FromMinutes(30));

            _logger.LogInformation("[{CorrelationId}] Product created successfully: {SKU}", correlationId, productDto.SKU);
            return Ok(productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[{CorrelationId}] Product creation failed: {SKU}", correlationId, request.SKU);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public ActionResult<IEnumerable<ProductProfileDto>> GetAll()
    {
        if (!_cache.TryGetValue("all_products", out List<ProductProfileDto>? cachedProducts))
        {
            // Cachează doar DTO-urile
            cachedProducts = _products;
            _cache.Set("all_products", cachedProducts, TimeSpan.FromMinutes(30));
        }

        return Ok(cachedProducts);
    }

    [HttpGet("{sku}")]
    public ActionResult<ProductProfileDto> GetBySku(string sku)
    {
        var product = _products.FirstOrDefault(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));
        if (product == null)
            return NotFound(new { error = "Product not found" });

        return Ok(product);
    }
}
