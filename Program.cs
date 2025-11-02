using proiect_individual_lab_dotnet.Handlers;
using proiect_individual_lab_dotnet.Mapping;
using proiect_individual_lab_dotnet.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.AddConsole();

// Adaugă serviciile de caching
builder.Services.AddMemoryCache();

// Adaugă controllere
builder.Services.AddControllers();

// AutoMapper
builder.Services.AddTransient<CategoryDisplayResolver>();
builder.Services.AddTransient<PriceFormatterResolver>();
builder.Services.AddTransient<ProductAgeResolver>();
builder.Services.AddTransient<BrandInitialsResolver>();
builder.Services.AddTransient<AvailabilityStatusResolver>();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AdvancedProductMappingProfile>();
}, typeof(Program).Assembly);

// Handlers
builder.Services.AddTransient<CreateProductHandler>();

var app = builder.Build();

// Middleware
app.UseMiddleware<CorrelationMiddleware>();

app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();