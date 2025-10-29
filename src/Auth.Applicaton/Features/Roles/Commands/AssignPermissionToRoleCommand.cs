using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Permission;
using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.RolePermission;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.Roles.Commands;
[RequirePermission(Permissions.RoleUpdate)]
public class AssignPermissionToRoleCommand : BaseRequest
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}
public class AssignPermissionToRoleCommandValidator : AbstractValidator<AssignPermissionToRoleCommand>
{
    public AssignPermissionToRoleCommandValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("Permission ID is required");
    }
}
public class AssignPermissionToToleCommandHandler(IRoleRepository roleRepository, IUnitOfWork unitOfWork, IPermissionRepository permissionRepository, IRolePermissionRepository rolePermissionRepository) : IRequestHandler<AssignPermissionToRoleCommand, Result>
{
    public async Task<Result> Handle(AssignPermissionToRoleCommand request, CancellationToken cancellationToken)
    {
        var roleExist = await roleRepository.AnyAsync(x => x.Id == request.RoleId, cancellationToken);
        if (!roleExist)
            return Result.Failure("Rol bulunamadı!");

        var permisisonExist = await permissionRepository.AnyAsync(x => x.Id == request.PermissionId, cancellationToken);
        if (!permisisonExist)
            return Result.Failure("Permission bulunamadı!");

        var exist = await rolePermissionRepository.AnyAsync(x => x.RoleId == request.RoleId && x.PermissionId == request.PermissionId, cancellationToken);

        if (exist)
            return Result.Failure("Permission zaten bu role atanmış!");

        var rolePermission = new RolePermission
        {
            PermissionId = request.PermissionId,
            RoleId = request.RoleId
        };

        await rolePermissionRepository.AddAsync(rolePermission);
        await unitOfWork.SaveChangesAsync();

        return Result.Success("Permission role başarılı bir şekilde atandı!");

    }
}
