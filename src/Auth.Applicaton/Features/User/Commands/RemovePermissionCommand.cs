using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.UserPermission;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.User.Commands;

[RequirePermission(Permissions.UserUpdate)]
public class RemovePermissionCommand : BaseRequest
{
    public Guid UserId { get; set; }
    public Guid PermissionId { get; set; }
}
public class RemovePermissionCommandValidator : AbstractValidator<RemovePermissionCommand>
{
    public RemovePermissionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("Permission ID is required");
    }
}

public class RemovePermissionCommandHandler(IUserPermissionRepository userPermissionRepository, IUnitOfWork unitOfWork) : IRequestHandler<RemovePermissionCommand, Result>
{
    public async Task<Result> Handle(RemovePermissionCommand request, CancellationToken cancellationToken)
    {
        var userPermission = await userPermissionRepository.FirstOrDefaultAsync(x => x.UserId == request.UserId && x.PermissionId == request.PermissionId, cancellationToken);
        if (userPermission is null)
            return Result.Failure("Permission ataması bulunamadı!");

        userPermissionRepository.Delete(userPermission);
        await unitOfWork.SaveChangesAsync();

        return Result.Success("İzin başarıyla kaldırıldı");
    }
}
