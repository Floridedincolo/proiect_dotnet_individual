using Microsoft.EntityFrameworkCore;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Features.Products.Create;
using proiect_individual_lab_dotnet.Features.Products.GetAll;
using proiect_individual_lab_dotnet.Features.Products.GetBySku;
using proiect_individual_lab_dotnet.Features.Products.Delete;
using proiect_individual_lab_dotnet.Mapping;
using proiect_individual_lab_dotnet.Middleware;
using FluentValidation;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// --------------------- Services ---------------------

// Controllers
builder.Services.AddControllers();

// DbContext (InMemory)
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlite(connection));
// AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
}, typeof(ProductMappingProfile), typeof(AdvancedProductMappingProfile));

/// FluentValidation
builder.Services.AddScoped<IValidator<CreateProductRequest>, CreateProductValidator>();
builder.Services.AddScoped<IValidator<IEnumerable<CreateProductRequest>>, CreateProductBatchValidator>();


// Handlers (DI)
builder.Services.AddScoped<CreateProductHandler>();
builder.Services.AddScoped<GetAllProductsHandler>();
builder.Services.AddScoped<GetProductBySkuHandler>();
builder.Services.AddScoped<DeleteProductHandler>();

// Memory cache & Logging
builder.Services.AddMemoryCache();
builder.Services.AddLogging();


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --------------------- App Pipeline ---------------------

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
    db.Database.EnsureCreated();
}

// Middleware pipeline
app.UseMiddleware<CorrelationMiddleware>();

app.UseRouting();

// Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product API V1");
    c.RoutePrefix = string.Empty; // Swagger la http://localhost:port/
});

// Map controllers
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();