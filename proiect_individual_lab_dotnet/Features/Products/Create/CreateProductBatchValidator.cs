using FluentValidation;
using System.Collections.Generic;

namespace proiect_individual_lab_dotnet.Features.Products.Create
{
    public class CreateProductBatchValidator : AbstractValidator<IEnumerable<CreateProductRequest>>
    {
        public CreateProductBatchValidator(IValidator<CreateProductRequest> singleValidator)
        {
            RuleForEach(x => x).SetValidator(singleValidator);
        }
    }
}