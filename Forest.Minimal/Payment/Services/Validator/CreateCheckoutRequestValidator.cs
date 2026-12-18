using FluentValidation;
using Forest.Minimal.Payment.Handlers;

namespace Forest.Minimal.Payment.Services.Validator;

public sealed class CreateCheckoutRequestValidator : AbstractValidator<CreateCheckoutRequest>
{
    public CreateCheckoutRequestValidator()
    {
        RuleFor(static x => x.Products)
            .NotEmpty().WithMessage("Debe seleccionar al menos un producto.")
            .Must(static products => products.All(static id => id != Guid.Empty))
            .WithMessage("Los productos seleccionados no son válidos.");
    }
}
