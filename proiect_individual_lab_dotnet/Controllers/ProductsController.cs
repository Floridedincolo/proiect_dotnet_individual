using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Features.Products.Create;
using proiect_individual_lab_dotnet.Features.Products.Delete;
using proiect_individual_lab_dotnet.Features.Products.GetAll;
using proiect_individual_lab_dotnet.Features.Products.GetBySku;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createHandler;
    private readonly IValidator<CreateProductRequest> _createValidator;
    private readonly GetAllProductsHandler _getAllHandler;
    private readonly GetProductBySkuHandler _getBySkuHandler;
    private readonly DeleteProductHandler _deleteHandler;
    private readonly ApplicationContext _context;

    public ProductsController(
        CreateProductHandler createHandler,
        IValidator<CreateProductRequest> createValidator,
        GetAllProductsHandler getAllHandler,
        GetProductBySkuHandler getBySkuHandler,
        DeleteProductHandler deleteHandler,
        ApplicationContext context) // <-- injectăm contextul
    {
        _createHandler = createHandler;
        _createValidator = createValidator;
        _getAllHandler = getAllHandler;
        _getBySkuHandler = getBySkuHandler;
        _deleteHandler = deleteHandler;
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        var validationResult = await _createValidator.ValidateAsync(request);
        if (!validationResult.IsValid) return BadRequest(validationResult.Errors);

        var dto = await _createHandler.HandleAsync(request);
        return CreatedAtAction(nameof(GetBySku), new { sku = dto.SKU }, dto);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _getAllHandler.HandleAsync();
        return Ok(products);
    }

    [HttpGet("{sku}")]
    public async Task<IActionResult> GetBySku(string sku)
    {
        var product = await _getBySkuHandler.HandleAsync(new GetProductBySkuRequest(sku));
        if (product == null) return NotFound(new { error = "Product not found" });
        return Ok(product);
    }

    [HttpDelete("{sku}")]
    public async Task<IActionResult> Delete(string sku)
    {
        var success = await _deleteHandler.HandleAsync(new DeleteProductRequest(sku));
        if (!success) return NotFound(new { error = "Product not found" });
        return NoContent();
    }

    [HttpPost("batch")]
    public async Task<IActionResult> CreateBatch([FromBody] IEnumerable<CreateProductRequest> requests)
    {
        if (requests == null || !requests.Any())
            return BadRequest(new { error = "No products provided" });

        // Folosim validatorul batch
        var batchValidator = new CreateProductBatchValidator(_createValidator);
        var validationResult = await batchValidator.ValidateAsync(requests);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var results = new List<object>();

        // Transaction EF Core pentru atomicitate completă
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var request in requests)
            {
                var dto = await _createHandler.HandleAsync(request);
                var url = Url.Action(nameof(GetBySku), new { sku = dto.SKU });
                results.Add(new { Product = dto, Url = url });
            }

            await transaction.CommitAsync();
            return Created("", results);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { error = "Batch creation failed", message = ex.Message });
        }
    }
}
