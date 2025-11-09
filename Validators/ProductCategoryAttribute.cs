
using System.ComponentModel.DataAnnotations;
using System.Linq;
using proiect_individual_lab_dotnet.Models;

namespace proiect_individual_lab_dotnet.Validators
{
    public class ProductCategoryAttribute : ValidationAttribute
    {
        private readonly ProductCategory[] _allowedCategories;

        public ProductCategoryAttribute(params ProductCategory[] allowedCategories)
        {
            _allowedCategories = allowedCategories;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is ProductCategory category && _allowedCategories.Contains(category))
            {
                return ValidationResult.Success;
            }

            var allowedCategoriesStr = string.Join(", ", _allowedCategories.Select(c => c.ToString()));
            return new ValidationResult($"Invalid product category. Allowed categories are: {allowedCategoriesStr}.");
        }
    }
}
