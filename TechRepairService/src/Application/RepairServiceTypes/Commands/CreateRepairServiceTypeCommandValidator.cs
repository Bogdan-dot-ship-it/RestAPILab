using FluentValidation;

namespace Application.RepairServiceTypes.Commands;

public class CreateRepairServiceTypeCommandValidator : AbstractValidator<CreateRepairServiceTypeCommand>
{
    public CreateRepairServiceTypeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255);
    }
}