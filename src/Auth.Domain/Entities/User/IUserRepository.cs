using GenericRepository;

namespace Auth.Domain.Entities.User;
public interface IUserRepository : IRepository<AppUser>
{
    Task<List<UserListDto>> GetPagedUsersAsync(int page, int pageSize, string? searchTerm);
    Task<AppUser?> GetUserWithRolesAndPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
}
public class UserListDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public List<string> Roles { get; set; } = new();
}