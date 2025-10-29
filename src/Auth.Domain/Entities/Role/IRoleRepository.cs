using GenericRepository;

namespace Auth.Domain.Entities.Role;
public interface IRoleRepository : IRepository<AppRole>
{
    Task<AppRole?> GetRoleWithPermissionsAsync(Guid roleId, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string roleName, Guid? excludeRoleId = null, CancellationToken cancellationToken = default);
    Task<List<AppRole>> GetRolesWithUsersAndPermissionsAsync(CancellationToken cancellationToken = default);
    Task<AppRole?> GetRoleWithUsersAndPermissionsAsync(Guid roleId, CancellationToken cancellationToken = default);
}
