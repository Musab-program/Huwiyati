namespace Huwiyati.Application.Authentication.Validators;

using FluentValidation;
using Huwiyati.Application.Authentication.Commands;

/// <summary>
/// Validator for enforcing required attributes on <see cref="UnsuspendCitizenAccountCommand"/>.
/// </summary>
public class UnsuspendCitizenAccountCommandValidator : AbstractValidator<UnsuspendCitizenAccountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnsuspendCitizenAccountCommandValidator"/> class.
    /// </summary>
    public UnsuspendCitizenAccountCommandValidator()
    {
        RuleFor(x => x.NationalNumber)
            .NotEmpty().WithMessage("National Number is required.")
            .MaximumLength(20).WithMessage("National Number must not exceed 20 characters.")
            .Matches(@"^\d+$").WithMessage("National Number must contain digits only.");
    }
}
