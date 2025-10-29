using Auth.Domain.Entities.Permission;
using Auth.Infrastructure.Context;
using GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Repositories;
public class PermissionRepository : Repository<Permission, AppDbContext>, IPermissionRepository
{
    private readonly AppDbContext _context;
    public PermissionRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<string>> GetDistinctCategoriesAsync(CancellationToken cancellationToken = default)
        => await _context.Set<Permission>().Select(x => x.Category).Distinct().OrderBy(x => x).ToListAsync(cancellationToken);
}
