using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.RolePermission;
using Auth.Domain.Entities.UserRole;
using Auth.Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Auth.Applicaton.Features.Roles.Commands;
[RequirePermission(Permissions.RoleDelete)]
public class DeleteRoleCommand : BaseRequest
{
    public Guid Id { get; set; }
}

public class DeleteRoleCommandHandler(RoleManager<AppRole> roleManager, IUserRoleRepository userRoleRepository, IRolePermissionRepository rolePermissionRepository) : IRequestHandler<DeleteRoleCommand, Result>
{
    public async Task<Result> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.Id.ToString());
        if (role is null)
            return Result.Failure("Role bulunamadı!");

        var hasUsers = await userRoleRepository.AnyAsync(x => x.RoleId == request.Id, cancellationToken);
        if (hasUsers)
            return Result.Failure("Bu rol herhangi bir kullanıcıya atandığı için silinemez!");

        var rolePermissions = await rolePermissionRepository.Where(x => x.RoleId == request.Id).ToListAsync(cancellationToken);

        rolePermissionRepository.DeleteRange(rolePermissions);

        var result = await roleManager.DeleteAsync(role);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(x => x.Description).ToList();
            return Result.Failure("Rol silme işlemi başarısız!", errors);
        }
        return Result.Success("Role başarıyla silindi!");
    }
}
