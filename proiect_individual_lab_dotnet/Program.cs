
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Handlers;
using proiect_individual_lab_dotnet.Mapping;
using proiect_individual_lab_dotnet.Middleware;
using proiect_individual_lab_dotnet.Validators;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.AddConsole();

// Înregistrează DbContext cu baza de date in-memory
builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseInMemoryDatabase("ProductDb"));

// Adaugă serviciile de caching
builder.Services.AddMemoryCache();

// Adaugă controllere și configurează FluentValidation
builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductProfileValidator>();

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

// Înregistrează endpoint-urile pentru controllere
app.MapControllers();

app.Run();
