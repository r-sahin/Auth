using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Features.User.Commands;
using Auth.Applicaton.Features.User.Queries;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Role;
using Auth.Domain.Results;
using MediatR;

namespace Auth.Applicaton.Features.Roles.Queries;

[RequirePermission(Permissions.RoleView)]
public class GetRoleByIdQuery : BaseRequest<RoleDetailDto>
{
    public Guid Id { get; set; }
}

public class RoleDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public List<PermissionDto> Permissions { get; set; } = new();
    public List<UserDto> Users { get; set; } = new();
}

public class GetRoleByIdQueryHandler(IRoleRepository roleRepository) : IRequestHandler<GetRoleByIdQuery, Result<RoleDetailDto>>
{
    public async Task<Result<RoleDetailDto>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await roleRepository.GetRoleWithUsersAndPermissionsAsync(request.Id, cancellationToken);

        if (role is null)
            return Result.Failure<RoleDetailDto>("Rol bulunamadı!");

        var roleDetail = new RoleDetailDto
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            CreatedDate = role.CreatedDate,
            UpdatedDate = role.UpdatedDate,
            Permissions = role.RolePermissions.Select(x => new PermissionDto
            {
                Id = x.Permission.Id,
                Name = x.Permission.Name,
                Code = x.Permission.Code,
                Category = x.Permission.Category,
                Description = x.Permission.Description
            }).OrderBy(x => x.Category).ThenBy(x => x.Name).ToList(),
            Users = role.UserRoles.Select(x => new UserDto
            {
                Id = x.User.Id,
                FirstName = x.User.FirstName,
                LastName = x.User.LastName,
                Email = x.User.Email!,
                UserName = x.User.UserName!
            }).OrderBy(x => x.FirstName).ThenBy(x => x.LastName).ToList()
        };

        return Result.Success<RoleDetailDto>(roleDetail, "Rol kullanıcı ve izin bilgileriyle başarıyla getirildi!");
    }
}
