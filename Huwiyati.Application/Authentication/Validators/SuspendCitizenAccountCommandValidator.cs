namespace Huwiyati.Application.Authentication.Validators;

using FluentValidation;
using Huwiyati.Application.Authentication.Commands;

/// <summary>
/// Validator for enforcing required attributes and limits on <see cref="SuspendCitizenAccountCommand"/>.
/// </summary>
public class SuspendCitizenAccountCommandValidator : AbstractValidator<SuspendCitizenAccountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SuspendCitizenAccountCommandValidator"/> class.
    /// </summary>
    public SuspendCitizenAccountCommandValidator()
    {
        RuleFor(x => x.NationalNumber)
            .NotEmpty().WithMessage("National Number is required.")
            .MaximumLength(20).WithMessage("National Number must not exceed 20 characters.")
            .Matches(@"^\d+$").WithMessage("National Number must contain digits only.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Suspension reason is required.")
            .MinimumLength(5).WithMessage("Suspension reason must be at least 5 characters long.")
            .MaximumLength(500).WithMessage("Suspension reason must not exceed 500 characters.");
    }
}
