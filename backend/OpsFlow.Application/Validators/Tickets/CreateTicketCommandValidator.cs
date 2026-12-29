using FluentValidation;
using OpsFlow.Application.Commands.Tickets;

namespace OpsFlow.Application.Validators.Tickets;

public class CreateTicketCommandValidator
    : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(150);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(2000);

        RuleFor(x => x.CreatedByUserId)
            .GreaterThan(0);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);

        RuleFor(x => x.PriorityId)
            .GreaterThan(0);
    }
}