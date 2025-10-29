using Auth.Domain.Entities;

namespace Auth.Domain.Entities.Permission;
public class Permission : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    public virtual ICollection<RolePermission.RolePermission> RolePermissions { get; set; } = new List<RolePermission.RolePermission>();
    public virtual ICollection<UserPermission.UserPermission> UserPermissions { get; set; } = new List<UserPermission.UserPermission>();
}
