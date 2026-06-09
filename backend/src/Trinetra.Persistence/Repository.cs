using Microsoft.EntityFrameworkCore;
using Trinetra.Application.Common;
using Trinetra.Domain;

namespace Trinetra.Persistence;

public sealed class EfRepository<T> : IRepository<T> where T : Entity
{
    private readonly AppDbContext dbContext;

    public EfRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Set<T>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken)
    {
        await dbContext.Set<T>().AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public void Update(T entity)
    {
        dbContext.Set<T>().Update(entity);
    }
}

