using System.Security.Claims;

namespace Auth.Applicaton.Services;
public interface IPermissionService
{
    Task<bool> HasPermissionAsync(Guid userId, string permissionCode);
    Task<IList<string>> GetUserPermissionsAsync(Guid userId);
    Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permissionCode);
}
