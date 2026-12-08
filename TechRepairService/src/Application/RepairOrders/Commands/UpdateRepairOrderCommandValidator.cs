using FluentValidation;

namespace Application.RepairOrders.Commands;

public class UpdateRepairOrderCommandValidator : AbstractValidator<UpdateRepairOrderCommand>
{
    public UpdateRepairOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.ServiceTypeIds)
            .NotEmpty();

        RuleForEach(x => x.ServiceTypeIds)
            .NotEmpty();

        RuleFor(x => x.OrderNumber)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.DeviceModel)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.EstimatedCost)
            .GreaterThanOrEqualTo(0);
    }
}