
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace proiect_individual_lab_dotnet.Validators
{
    public class ValidSKUAttribute : ValidationAttribute, IClientModelValidator
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var sku = value as string;
            if (string.IsNullOrEmpty(sku))
            {
                return ValidationResult.Success;
            }

            sku = sku.Replace(" ", "");
            if (Regex.IsMatch(sku, @"^[a-zA-Z0-9-]{5,20}$"))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("SKU format is invalid. It must be alphanumeric with hyphens, 5-20 characters.");
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            if (context == null)
            {
                throw new System.ArgumentNullException(nameof(context));
            }

            context.Attributes.Add("data-val", "true");
            context.Attributes.Add("data-val-sku", "SKU format is invalid.");
        }
    }
}
