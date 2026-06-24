using FluentValidation;
using OpsDesk.Application.DTOs.Tickets;

namespace OpsDesk.Application.Validators;

public class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequest>
{
  private static readonly string[] ValidStatuses = ["Open", "InProgress", "Resolved", "Closed"];
  private static readonly string[] ValidPriorities = ["Low", "Medium", "High", "Critical"];

    public CreateTicketRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Status).NotEmpty().Must(s => ValidStatuses.Contains(s))
            .WithMessage("Invalid ticket status.");
        RuleFor(x => x.Priority).NotEmpty().Must(p => ValidPriorities.Contains(p))
            .WithMessage("Invalid ticket priority.");
        RuleFor(x => x.ClientId).NotEmpty();
    }
}

public class UpdateTicketRequestValidator : AbstractValidator<UpdateTicketRequest>
{
    public UpdateTicketRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Status).NotEmpty();
        RuleFor(x => x.Priority).NotEmpty();
        RuleFor(x => x.ClientId).NotEmpty();
    }
}
