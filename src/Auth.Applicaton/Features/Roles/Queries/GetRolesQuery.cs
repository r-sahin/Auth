using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Role;
using Auth.Domain.Results;
using MediatR;

namespace Auth.Applicaton.Features.Roles.Queries;
[RequirePermission(Permissions.RoleView)]
public class GetRolesQuery : BaseRequest<List<RoleListDto>>
{
}
public class RoleListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int UserCount { get; set; }
    public int PermissionCount { get; set; }
}

public class GetRolesQueryHandler(IRoleRepository roleRepository) : IRequestHandler<GetRolesQuery, Result<List<RoleListDto>>>
{
    public async Task<Result<List<RoleListDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await roleRepository.GetRolesWithUsersAndPermissionsAsync(cancellationToken);

        var roleDtos = roles
            .Select(x => new RoleListDto
            {
                Id = x.Id,
                Name = x.Name!,
                Description = x.Description,
                CreatedDate = x.CreatedDate,
                UserCount = x.UserRoles.Count,
                PermissionCount = x.RolePermissions.Count
            })
            .OrderBy(x => x.Name)
            .ToList();

        return Result.Success(roleDtos, "Roles retrieved successfully");
    }
}
