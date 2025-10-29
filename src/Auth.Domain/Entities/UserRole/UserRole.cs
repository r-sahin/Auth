using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.User;
using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities.UserRole;
public class UserRole : IdentityUserRole<Guid>
{
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    public string? AssignedBy { get; set; }

    public virtual AppUser User { get; set; } = null!;
    public virtual AppRole Role { get; set; } = null!;
}
