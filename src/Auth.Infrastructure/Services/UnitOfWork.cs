using Auth.Applicaton.Services;
using Auth.Infrastructure.Context;

namespace Auth.Infrastructure.Services;
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public void Dispose()
    {
        context.Dispose();
    }

    public async Task<int> SaveChangesAsync()
    {
        return await context.SaveChangesAsync();
    }
}
