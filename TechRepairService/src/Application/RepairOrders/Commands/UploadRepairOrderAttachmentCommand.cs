using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.RepairOrders.Exceptions;
using Domain.RepairAttachments;
using Domain.RepairOrders;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.RepairOrders.Commands;

public record UploadRepairOrderAttachmentCommand : IRequest<Either<RepairOrderException, RepairAttachment>>
{
    public required Guid RepairOrderId { get; init; }
    public required string OriginalName { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadRepairOrderAttachmentCommandValidator : AbstractValidator<UploadRepairOrderAttachmentCommand>
{
    public UploadRepairOrderAttachmentCommandValidator()
    {
        RuleFor(x => x.RepairOrderId).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255);
    }
}

public class UploadRepairOrderAttachmentCommandHandler(
    IRepairOrderRepository repairOrderRepository,
    IRepairAttachmentRepository attachmentRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadRepairOrderAttachmentCommand, Either<RepairOrderException, RepairAttachment>>
{
    public async Task<Either<RepairOrderException, RepairAttachment>> Handle(
        UploadRepairOrderAttachmentCommand request,
        CancellationToken cancellationToken)
    {
        var orderId = new RepairOrderId(request.RepairOrderId);
        var orderOption = await repairOrderRepository.GetById(orderId, cancellationToken);

        return await orderOption.MatchAsync(
            order => SaveAttachmentAsync(order.Id, request, cancellationToken),
            () => new RepairOrderNotFoundException(orderId));
    }

    private async Task<Either<RepairOrderException, RepairAttachment>> SaveAttachmentAsync(
        RepairOrderId orderId,
        UploadRepairOrderAttachmentCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var attachmentId = RepairAttachmentId.New();
            var extension = Path.GetExtension(request.OriginalName);
            var storagePath = $"{orderId.Value}/{attachmentId.Value}{extension}";

            var attachment = RepairAttachment.New(attachmentId, request.OriginalName, orderId);
            await attachmentRepository.Add(attachment, cancellationToken);
            await fileStorage.UploadAsync(request.FileStream, storagePath, cancellationToken);

            return attachment;
        }
        catch (Exception exception)
        {
            return new RepairOrderUnhandledException(orderId, exception);
        }
    }
}