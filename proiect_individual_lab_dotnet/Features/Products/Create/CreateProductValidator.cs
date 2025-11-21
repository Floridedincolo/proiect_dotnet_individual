using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Models;
using System.Text.RegularExpressions;

namespace proiect_individual_lab_dotnet.Features.Products.Create;

public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    private readonly ApplicationContext _context;
    private readonly ILogger<CreateProductValidator> _logger;

    public CreateProductValidator(ApplicationContext context, ILogger<CreateProductValidator> logger)
    {
        _context = context;
        _logger = logger;

        CascadeMode = CascadeMode.Stop;

        // ---------- Name ----------
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters.")
            .MustAsync(BeUniqueName).WithMessage("Product name must be unique per brand.")
            .Must((req, name) => BeAppropriateForCategory(req, name))
            .WithMessage("Name contains inappropriate words for this category.");

        // ---------- Brand ----------
        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("Brand is required.")
            .MinimumLength(2).WithMessage("Brand must have at least 2 characters.")
            .MaximumLength(100).WithMessage("Brand cannot exceed 100 characters.")
            .Matches(@"^[\p{L}0-9\s\-\.'`]+$").WithMessage("Brand contains invalid characters.");

        // ---------- SKU ----------
        RuleFor(x => x.SKU)
            .NotEmpty().WithMessage("SKU is required.")
            .Length(5, 20).WithMessage("SKU must be 5-20 characters.")
            .Matches(@"^[a-zA-Z0-9-]+$").WithMessage("SKU format invalid.")
            .MustAsync(BeUniqueSku).WithMessage("SKU must be unique.")
            .Must(BeValidSkuChecksum).WithMessage("SKU checksum invalid.");

        // ---------- Category ----------
        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid category.");

        // ---------- Price ----------
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0.")
            .LessThan(10000).WithMessage("Price must be less than 10,000.")
            .Must((req, price) => BeValidPriceForCategory(req, price))
            .WithMessage("Price does not meet category-specific constraints.");

        // ---------- ReleaseDate ----------
        RuleFor(x => x.ReleaseDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("ReleaseDate cannot be in the future.")
            .GreaterThanOrEqualTo(new DateTime(1900, 1, 1)).WithMessage("ReleaseDate cannot be before 1900.");

        // ---------- StockQuantity ----------
        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("StockQuantity cannot be negative.")
            .LessThanOrEqualTo(100000).WithMessage("StockQuantity cannot exceed 100,000.")
            .Must((req, stock) => BeValidStockForPrice(req, stock))
            .WithMessage("Expensive products must have limited stock.");

        // ---------- ImageUrl ----------
        RuleFor(x => x.ImageUrl)
            .Must(BeValidImageUrl).WithMessage("Invalid image URL.");
    }

    // ---------- Async DB checks ----------
    private async Task<bool> BeUniqueName(CreateProductRequest request, string name, CancellationToken ct)
    {
        return !await _context.Products.AnyAsync(
            p => p.Name == name && p.Brand == request.Brand, ct);
    }

    private async Task<bool> BeUniqueSku(CreateProductRequest request, string sku, CancellationToken ct)
    {
        return !await _context.Products.AnyAsync(p => p.SKU == sku, ct);
    }

    // ---------- Custom validators ----------
    private bool BeAppropriateForCategory(CreateProductRequest request, string name)
    {
        if (request.Category == ProductCategory.Home)
        {
            var inappropriateWords = new[] { "bomb", "weapon", "illegal" };
            return !inappropriateWords.Any(word => name.Contains(word, StringComparison.OrdinalIgnoreCase));
        }
        return true;
    }

    private bool BeValidPriceForCategory(CreateProductRequest request, decimal price)
    {
        if (request.Category == ProductCategory.Electronics)
            return price >= 50; // Electronics min $50
        if (request.Category == ProductCategory.Home)
            return price <= 200; // Home max $200
        return true;
    }

    private bool BeValidStockForPrice(CreateProductRequest request, int stock)
    {
        if (request.Price > 100 && stock > 20) return false; // Expensive products ≤20
        return true;
    }

    private bool BeValidSkuChecksum(CreateProductRequest request, string sku)
    {
        var sum = sku.Where(char.IsDigit).Sum(c => c - '0');
        return sum % 7 == 0;
    }

    private bool BeValidImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return true;
        return Regex.IsMatch(url, @"^https?:\/\/.*\.(jpg|jpeg|png|gif|webp)$", RegexOptions.IgnoreCase);
    }
}
