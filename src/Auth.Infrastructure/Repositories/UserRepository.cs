using Auth.Domain.Entities.User;
using Auth.Infrastructure.Context;
using GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Repositories;
public class UserRepository : Repository<AppUser, AppDbContext>, IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context) : base(context) { _context = context; }

    public async Task<List<UserListDto>> GetPagedUsersAsync(int page, int pageSize, string? searchTerm)
    {
        var query = _context.Users
          .Include(u => u.UserRoles)
              .ThenInclude(ur => ur.Role)
          .AsQueryable();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(u =>
                u.FirstName.Contains(searchTerm) ||
                u.LastName.Contains(searchTerm) ||
                u.Email.Contains(searchTerm) ||
                u.UserName!.Contains(searchTerm));
        }

        return await query
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserListDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email!,
                UserName = u.UserName!,
                CreatedDate = u.CreatedDate,
                Roles = u.UserRoles.Select(ur => ur.Role.Name!).ToList()
            })
            .ToListAsync();
    }

    public async Task<AppUser?> GetUserWithRolesAndPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Include(u => u.UserPermissions)
                    .ThenInclude(up => up.Permission)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }
}
