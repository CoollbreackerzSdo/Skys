using FluentValidation;
using Forest.Minimal.Common.Services.Validation;
using Forest.Minimal.Movies.Handlers;
using Microsoft.Extensions.Options;

namespace Forest.Minimal.Movies.Services.Validator;

public sealed class CreateMovieRequestValidator : AbstractValidator<CreateMovieRequest>
{
    public CreateMovieRequestValidator(IOptionsMonitor<ValidationConfiguration> configuration)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la película es obligatorio")
            .MaximumLength(200).WithMessage("El nombre de la película es demasiado largo");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción es obligatoria")
            .MaximumLength(500).WithMessage("La descripción es demasiado larga");

        RuleFor(x => x.State)
            .IsInEnum().WithMessage("El estado de la película no es válido");

        RuleFor(x => x.Photo).Custom((value, context) =>
        {
            if (value is null)
            {
                context.AddFailure("La portada de la película es obligatoria");
                return;
            }

            if (!configuration.CurrentValue.IsValidImg(value) || value.Length > configuration.CurrentValue.ValidImgMBSize)
                context.AddFailure("Archivo no valido");
        });
    }
}
