namespace Huwiyati.Application.Chatbot.Validators;

using FluentValidation;
using Huwiyati.Application.Chatbot.Commands;

/// <summary>
/// Validator defining input constraints for SendChatMessageCommand.
/// </summary>
public class SendChatMessageCommandValidator : AbstractValidator<SendChatMessageCommand>
{
    public SendChatMessageCommandValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(1000).WithMessage("Message must not exceed 1000 characters.");
    }
}
