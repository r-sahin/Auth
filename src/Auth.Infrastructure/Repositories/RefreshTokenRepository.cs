using Auth.Domain.Entities.RefreshToken;
using Auth.Infrastructure.Context;
using GenericRepository;

namespace Auth.Infrastructure.Repositories;
public class RefreshTokenRepository : Repository<RefreshToken, AppDbContext>, IRefreshTokenRepository
{
    public RefreshTokenRepository(AppDbContext context) : base(context)
    {

    }

}
