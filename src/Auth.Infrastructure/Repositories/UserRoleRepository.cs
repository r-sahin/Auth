using Auth.Domain.Entities.UserRole;
using Auth.Infrastructure.Context;
using GenericRepository;

namespace Auth.Infrastructure.Repositories;
public class UserRoleRepository : Repository<UserRole, AppDbContext>, IUserRoleRepository
{
    public UserRoleRepository(AppDbContext context) : base(context)
    {

    }
}
