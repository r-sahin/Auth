using GenericRepository;

namespace Auth.Domain.Entities.Permission;
public interface IPermissionRepository : IRepository<Permission>
{
    Task<List<string>> GetDistinctCategoriesAsync(CancellationToken cancellationToken = default);

}
