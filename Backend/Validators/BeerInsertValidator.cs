using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators
{
    public class BeerInsertValidator:AbstractValidator<BeerInsertDto>
    {
        public BeerInsertValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre es obligatorio");
            RuleFor(x => x.BrandId).NotEmpty().WithMessage("El Brand Id es Obligatorio").GreaterThan(0).WithMessage("El Brand Id debe ser mayor a 0");
        }
    }
}
