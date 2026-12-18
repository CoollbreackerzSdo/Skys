using FluentValidation;
using Forest.Minimal.Payment.Handlers;

namespace Forest.Minimal.Payment.Services.Validator;

public sealed class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(static x => x.ElementId)
            .NotEmpty().WithMessage("El elemento del producto es obligatorio.");

        RuleFor(static x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor que cero.");
    }
}
