
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace proiect_individual_lab_dotnet.Validators
{
    public class PriceRangeAttribute : ValidationAttribute
    {
        private readonly decimal _minPrice;
        private readonly decimal _maxPrice;

        public PriceRangeAttribute(double minPrice, double maxPrice)
        {
            _minPrice = (decimal)minPrice;
            _maxPrice = (decimal)maxPrice;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is decimal price)
            {
                if (price >= _minPrice && price <= _maxPrice)
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult($"Price must be between {_minPrice.ToString("C", CultureInfo.CurrentCulture)} and {_maxPrice.ToString("C", CultureInfo.CurrentCulture)}.");
        }
    }
}
