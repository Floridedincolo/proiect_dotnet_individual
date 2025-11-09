
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using proiect_individual_lab_dotnet.Data;
using proiect_individual_lab_dotnet.Dtos;
using proiect_individual_lab_dotnet.Models;

namespace proiect_individual_lab_dotnet.Validators
{
    public class CreateProductProfileValidator : AbstractValidator<CreateProductProfileRequest>
    {
        private readonly ApplicationContext _context;
        private readonly ILogger<CreateProductProfileValidator> _logger;
        private static readonly string[] InappropriateWords = { "inappropriate", "badword" };
        private static readonly string[] TechKeywords = { "tech", "gadget", "smart" };
        private static readonly string[] HomeInappropriateWords = { "homebad" };


        public CreateProductProfileValidator(ApplicationContext context, ILogger<CreateProductProfileValidator> logger)
        {
            _context = context;
            _logger = logger;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .Length(1, 200).WithMessage("Product name must be between 1 and 200 characters.")
                .Must(BeValidName).WithMessage("Product name contains inappropriate content.")
                .MustAsync(BeUniqueName).WithMessage("Product name must be unique for the same brand.");

            RuleFor(x => x.Brand)
                .NotEmpty().WithMessage("Brand is required.")
                .Length(2, 100).WithMessage("Brand must be between 2 and 100 characters.")
                .Must(BeValidBrandName).WithMessage("Brand contains invalid characters.");

            RuleFor(x => x.SKU)
                .NotEmpty().WithMessage("SKU is required.")
                .Must(BeValidSku).WithMessage("SKU format is invalid. It must be alphanumeric with hyphens, 5-20 characters.")
                .MustAsync(BeUniqueSku).WithMessage("SKU must be unique.");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Invalid product category.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.")
                .LessThan(10000).WithMessage("Price must be less than $10,000.");

            RuleFor(x => x.ReleaseDate)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Release date cannot be in the future.")
                .GreaterThan(new DateTime(1900, 1, 1)).WithMessage("Release date cannot be before the year 1900.");

            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.")
                .LessThanOrEqualTo(100000).WithMessage("Stock quantity cannot exceed 100,000.");

            RuleFor(x => x.ImageUrl)
                .Must(BeValidImageUrl).When(x => !string.IsNullOrEmpty(x.ImageUrl)).WithMessage("Invalid image URL.");
            
            RuleFor(x => x)
                .MustAsync(PassBusinessRules).WithMessage("Product does not meet business rule requirements.");

            When(x => x.Category == ProductCategory.Electronics, () => {
                RuleFor(x => x.Price).GreaterThanOrEqualTo(50).WithMessage("Electronics must have a minimum price of $50.");
                RuleFor(x => x.Name).Must(ContainTechnologyKeywords).WithMessage("Electronics product name must contain technology keywords.");
                RuleFor(x => x.ReleaseDate).Must(d => d > DateTime.Now.AddYears(-5)).WithMessage("Electronics must be released within the last 5 years.");
            });

            When(x => x.Category == ProductCategory.Home, () => {
                RuleFor(x => x.Price).LessThanOrEqualTo(200).WithMessage("Home products cannot exceed $200.");
                RuleFor(x => x.Name).Must(BeAppropriateForHome).WithMessage("Product name is not appropriate for home products.");
            });

            When(x => x.Category == ProductCategory.Clothing, () => {
                RuleFor(x => x.Brand).MinimumLength(3).WithMessage("Clothing brand name must be at least 3 characters.");
            });

            RuleFor(x => x.StockQuantity)
                .LessThanOrEqualTo(20)
                .When(x => x.Price > 100)
                .WithMessage("Products over $100 must have a stock of 20 or less.");
        }

        private bool BeValidName(string name)
        {
            if (string.IsNullOrEmpty(name)) return true;
            return !InappropriateWords.Any(word => name.Contains(word, StringComparison.OrdinalIgnoreCase));
        }

        private async Task<bool> BeUniqueName(CreateProductProfileRequest request, string name, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Checking for unique name for brand {Brand}", request.Brand);
            return !await _context.Products.AnyAsync(p => p.Name == name && p.Brand == request.Brand, cancellationToken);
        }

        private bool BeValidBrandName(string brandName)
        {
            if (string.IsNullOrEmpty(brandName)) return true;
            return Regex.IsMatch(brandName, @"^[a-zA-Z\s\-'\.]+$");
        }

        private bool BeValidSku(string sku)
        {
            if (string.IsNullOrEmpty(sku)) return true;
            return Regex.IsMatch(sku, @"^[a-zA-Z0-9-]{5,20}$");
        }

        private async Task<bool> BeUniqueSku(string sku, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Checking for unique SKU: {SKU}", sku);
            return !await _context.Products.AnyAsync(p => p.SKU == sku, cancellationToken);
        }

        private bool BeValidImageUrl(string? url)
        {
            if (string.IsNullOrEmpty(url)) return true;
            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps)
                   && (url.EndsWith(".jpg") || url.EndsWith(".jpeg") || url.EndsWith(".png") || url.EndsWith(".gif") || url.EndsWith(".webp"));
        }

        private async Task<bool> PassBusinessRules(CreateProductProfileRequest request, CancellationToken cancellationToken)
        {
            // Rule 1: Daily product addition limit
            var today = DateTime.UtcNow.Date;
            var dailyCount = await _context.Products.CountAsync(p => p.CreatedAt >= today, cancellationToken);
            if (dailyCount >= 500)
            {
                _logger.LogWarning("Daily product addition limit reached.");
                return false;
            }

            // Rule 2 is handled by conditional validation
            // Rule 3 is handled by conditional validation

            // Rule 4: High-value product stock limit
            if (request.Price > 500 && request.StockQuantity > 10)
            {
                _logger.LogWarning("High-value product stock limit exceeded for product {Name}", request.Name);
                return false;
            }
            
            return true;
        }

        private bool ContainTechnologyKeywords(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return TechKeywords.Any(keyword => name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        private bool BeAppropriateForHome(string name)
        {
            if (string.IsNullOrEmpty(name)) return true;
            return !HomeInappropriateWords.Any(word => name.Contains(word, StringComparison.OrdinalIgnoreCase));
        }
    }
}
