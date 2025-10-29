namespace Auth.Applicaton.Services;
public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync();
}
