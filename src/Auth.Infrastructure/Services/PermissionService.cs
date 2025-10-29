using Auth.Applicaton.Services;
using Auth.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Auth.Infrastructure.Services;
public class PermissionService(AppDbContext context) : IPermissionService
{
    public async Task<IList<string>> GetUserPermissionsAsync(Guid userId)
    {
        var permissions = new HashSet<string>();


        var directPermissions = await context.UserPermissions
            .Include(up => up.Permission)
            .Where(up => up.UserId == userId)
            .Select(up => up.Permission.Code)
            .ToListAsync();

        foreach (var permission in directPermissions)
            permissions.Add(permission);


        var rolePermissions = await context.UserRoles
            .Include(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Code))
            .ToListAsync();

        foreach (var permission in rolePermissions)
            permissions.Add(permission);

        return permissions.ToList();
    }

    public async Task<bool> HasPermissionAsync(Guid userId, string permissionCode)
    {
        var hasDirectPermission = await context.UserPermissions
          .Include(up => up.Permission)
          .AnyAsync(up => up.UserId == userId && up.Permission.Code == permissionCode);

        if (hasDirectPermission)
            return true;


        var hasRolePermission = await context.UserRoles
            .Include(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .AnyAsync(ur => ur.UserId == userId &&
                           ur.Role.RolePermissions.Any(rp => rp.Permission.Code == permissionCode));

        return hasRolePermission;
    }

    public async Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permissionCode)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            return false;


        var permissionClaims = user.FindAll("Permission").Select(c => c.Value);
        if (permissionClaims.Contains(permissionCode))
            return true;


        return await HasPermissionAsync(userId, permissionCode);
    }
}
