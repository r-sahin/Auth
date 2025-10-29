using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.RolePermission;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.Roles.Commands;
[RequirePermission(Permissions.RoleUpdate)]
public class RemovePermissionFromRoleCommand : BaseRequest
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}
public class RemovePermissionFromRoleCommandValidator : AbstractValidator<RemovePermissionFromRoleCommand>
{
    public RemovePermissionFromRoleCommandValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("Permission ID is required");
    }
}

public class RemovePermissionFromRoleCommandHandler(IRolePermissionRepository rolePermissionRepository, IUnitOfWork unitOfWork) : IRequestHandler<RemovePermissionFromRoleCommand, Result>
{
    public async Task<Result> Handle(RemovePermissionFromRoleCommand request, CancellationToken cancellationToken)
    {
        var rolePermission = await rolePermissionRepository.FirstOrDefaultAsync(x => x.RoleId == request.RoleId && x.PermissionId == request.PermissionId, cancellationToken);
        if (rolePermission is null)
            return Result.Failure("Permission kaldırma işlemi başarısız!");

        rolePermissionRepository.Delete(rolePermission);
        await unitOfWork.SaveChangesAsync();

        return Result.Success("Rolden permission silme işlemi başarılı!");
    }
}

