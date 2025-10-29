using Auth.Domain.Entities.User;

namespace Auth.Domain.Entities.UserPermission;
public class UserPermission : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid PermissionId { get; set; }

    public virtual AppUser User { get; set; } = null!;
    public virtual Permission.Permission Permission { get; set; } = null!;
}
