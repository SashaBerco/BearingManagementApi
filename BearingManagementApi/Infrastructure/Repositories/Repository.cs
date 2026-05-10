using BearingManagementApi.Application.Interfaces;
using BearingManagementApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BearingManagementApi.Infrastructure.Repositories;

public class Repository<T>(BearingDbContext dbContext) : IRepository<T> where T : class
{
    protected readonly BearingDbContext DbContext = dbContext;
    private readonly DbSet<T> _dbSet = dbContext.Set<T>();
    
    
    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(id, cancellationToken);
    }

    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await DbContext.SaveChangesAsync(cancellationToken);
    }
}