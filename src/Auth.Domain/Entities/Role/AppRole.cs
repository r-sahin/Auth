using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities.Role;
public class AppRole : IdentityRole<Guid>
{
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public bool IsDeleted { get; set; } = false;
    public virtual ICollection<UserRole.UserRole> UserRoles { get; set; } = new List<UserRole.UserRole>();
    public virtual ICollection<RolePermission.RolePermission> RolePermissions { get; set; } = new List<RolePermission.RolePermission>();
}
