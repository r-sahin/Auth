using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Domain.Constants;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using MediatR;

namespace Auth.Applicaton.Features.User.Queries;
[RequirePermission(Permissions.UserView)]
public class GetUserByIdQuery : BaseRequest<UserDetailDto>
{
    public Guid Id { get; set; }
}
public class UserDetailDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public List<RoleDto> Roles { get; set; } = new();
    public List<PermissionDto> Permissions { get; set; } = new();
}
public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class PermissionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class GetUserByIdQueryHandler(IUserRepository userRepository) : IRequestHandler<GetUserByIdQuery, Result<UserDetailDto>>
{
    public async Task<Result<UserDetailDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetUserWithRolesAndPermissionsAsync(request.Id, cancellationToken);
        if (user is null)
            return Result.Failure<UserDetailDto>("Kullanıcı bulunamadı!");

        var userDetail = new UserDetailDto()
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            UserName = user.UserName!,
            CreatedDate = user.CreatedDate,
            UpdatedDate = user.UpdatedDate,
            Roles = user.UserRoles.Select(x => new RoleDto
            {
                Id = x.Role.Id,
                Name = x.Role.Name!,
                Description = x.Role.Description
            }).ToList(),
            Permissions = GetUserPermissions(user)
        };
        return Result.Success(userDetail, "Kullanıcı başarıyla getirildi!");
    }

    private static List<PermissionDto> GetUserPermissions(AppUser user)
    {
        var permissions = new Dictionary<Guid, PermissionDto>();


        foreach (var userPermission in user.UserPermissions)
        {
            permissions[userPermission.Permission.Id] = new PermissionDto
            {
                Id = userPermission.Permission.Id,
                Name = userPermission.Permission.Name,
                Code = userPermission.Permission.Code,
                Description = userPermission.Permission.Description,
                Category = userPermission.Permission.Category
            };
        }


        foreach (var userRole in user.UserRoles)
        {
            foreach (var rolePermission in userRole.Role.RolePermissions)
            {
                permissions[rolePermission.Permission.Id] = new PermissionDto
                {
                    Id = rolePermission.Permission.Id,
                    Name = rolePermission.Permission.Name,
                    Code = rolePermission.Permission.Code,
                    Description = rolePermission.Permission.Description,
                    Category = rolePermission.Permission.Category
                };
            }

        }
        return permissions.Values.OrderBy(p => p.Category).ThenBy(p => p.Name).ToList();
    }
}
