using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities.User;
public class AppUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public bool IsDeleted { get; set; } = false;

    public virtual ICollection<UserRole.UserRole> UserRoles { get; set; } = new List<UserRole.UserRole>();
    public virtual ICollection<UserPermission.UserPermission> UserPermissions { get; set; } = new List<UserPermission.UserPermission>();
    public virtual ICollection<RefreshToken.RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken.RefreshToken>();
}
