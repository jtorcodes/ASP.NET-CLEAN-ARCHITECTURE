using Server.Application.Interfaces.Repository;

namespace Server.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DataContext _dataContext;

    public UnitOfWork(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public void Add<T>(T entity) where T : class
    {
        _dataContext.Set<T>().Add(entity);
    }

    public void Update<T>(T entity) where T : class
    {
        _dataContext.Set<T>().Update(entity);
    }

    public Task<int> SaveChangesAsync(CancellationToken token)
    {
        return _dataContext.SaveChangesAsync(token);
    }
}