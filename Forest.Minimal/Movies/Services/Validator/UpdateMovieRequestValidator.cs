using FluentValidation;
using Forest.Minimal.Common.Services.Validation;
using Forest.Minimal.Movies.Handlers;
using Microsoft.Extensions.Options;

namespace Forest.Minimal.Movies.Services.Validator;

public sealed class UpdateMovieRequestValidator : AbstractValidator<UpdateMovieRequest>
{
    public UpdateMovieRequestValidator(IOptionsMonitor<ValidationConfiguration> configuration)
    {
        RuleFor(x => x.Name)
            .MaximumLength(200).WithMessage("El nombre de la película es demasiado largo");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("La descripción es demasiado larga");

        RuleFor(x => x.State)
            .IsInEnum().WithMessage("El estado de la película no es válido");

        RuleFor(x => x.Photo).Custom((value, context) =>
        {
            if (value is null) return;

            if (!configuration.CurrentValue.IsValidImg(value) || value.Length > configuration.CurrentValue.ValidImgMBSize)
                context.AddFailure("Archivo no valido");
        });
    }
}
