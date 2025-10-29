using Auth.Domain.Entities.Role;
using Auth.Infrastructure.Context;
using GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Repositories;
public class RoleRepository : Repository<AppRole, AppDbContext>, IRoleRepository
{
    private readonly AppDbContext _context;
    public RoleRepository(AppDbContext context) : base(context) { _context = context; }

    public async Task<List<AppRole>> GetRolesWithUsersAndPermissionsAsync(CancellationToken cancellationToken = default)
         => await _context.Set<AppRole>()
            .Include(r => r.UserRoles)
            .Include(r => r.RolePermissions)
            .ToListAsync(cancellationToken);

    public async Task<AppRole?> GetRoleWithPermissionsAsync(Guid roleId, CancellationToken cancellationToken = default)
         => await _context.Roles.Include(x => x.RolePermissions).FirstOrDefaultAsync(x => x.Id == roleId, cancellationToken);

    public async Task<AppRole?> GetRoleWithUsersAndPermissionsAsync(Guid roleId, CancellationToken cancellationToken = default)
        => await _context.Set<AppRole>()
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

    public async Task<bool> NameExistsAsync(string roleName, Guid? excludeRoleId = null, CancellationToken cancellationToken = default)
        => await _context.Roles.AnyAsync(x => x.Name == roleName && (!excludeRoleId.HasValue || x.Id != excludeRoleId.Value), cancellationToken);
}
