using FluentValidation;
using HIMS.Models;
using System.ComponentModel.DataAnnotations;

namespace HIMS.Validators
{
    public class ProductValidator : AbstractValidator<ProductRequestServiceModel>
    {
        public ProductValidator()
        {
            RuleFor(p => p.Name).NotNull().NotEmpty();
            RuleFor(p => p.Price).NotNull();
        }
    }
}
