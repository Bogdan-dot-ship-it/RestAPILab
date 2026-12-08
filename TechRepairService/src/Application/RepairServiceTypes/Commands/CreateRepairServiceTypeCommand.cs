using Application.Common.Interfaces.Repositories;
using Application.RepairServiceTypes.Exceptions;
using Domain.RepairServiceTypes;
using LanguageExt;
using MediatR;

namespace Application.RepairServiceTypes.Commands;

public record CreateRepairServiceTypeCommand : IRequest<Either<RepairServiceTypeException, RepairServiceType>>
{
    public required string Name { get; init; }
}

public class CreateRepairServiceTypeCommandHandler(IRepairServiceTypeRepository repository)
    : IRequestHandler<CreateRepairServiceTypeCommand, Either<RepairServiceTypeException, RepairServiceType>>
{
    public async Task<Either<RepairServiceTypeException, RepairServiceType>> Handle(
        CreateRepairServiceTypeCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetByName(request.Name, cancellationToken);

        return await existing.MatchAsync(
            st => new RepairServiceTypeAlreadyExistsException(st.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<RepairServiceTypeException, RepairServiceType>> CreateEntity(
        CreateRepairServiceTypeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var entity = RepairServiceType.New(RepairServiceTypeId.New(), request.Name);
            return await repository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new RepairServiceTypeUnhandledException(RepairServiceTypeId.Empty(), exception);
        }
    }
}