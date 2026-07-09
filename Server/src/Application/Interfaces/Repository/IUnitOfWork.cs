namespace Server.Application.Interfaces.Repository;

public interface IUnitOfWork
{
    void Add<T>(T entity) where T : class;
    void Update<T>(T entity) where T : class;

    Task<int> SaveChangesAsync(CancellationToken token);
}