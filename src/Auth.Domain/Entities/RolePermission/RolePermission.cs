using Auth.Domain.Entities.Role;

namespace Auth.Domain.Entities.RolePermission;
public class RolePermission : BaseEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public virtual AppRole Role { get; set; } = null!;
    public virtual Permission.Permission Permission { get; set; } = null!;
}
