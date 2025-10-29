using Auth.Domain.Entities.UserPermission;
using Auth.Infrastructure.Context;
using GenericRepository;

namespace Auth.Infrastructure.Repositories;
public class UserPermissionRepository : Repository<UserPermission, AppDbContext>, IUserPermissionRepository
{
    public UserPermissionRepository(AppDbContext context) : base(context)
    {

    }
}
