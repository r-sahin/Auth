using Auth.Domain.Entities.RolePermission;
using Auth.Infrastructure.Context;
using GenericRepository;

namespace Auth.Infrastructure.Repositories;
public class RolePermissionRepository : Repository<RolePermission, AppDbContext>, IRolePermissionRepository
{
    public RolePermissionRepository(AppDbContext context) : base(context)
    {

    }
}
