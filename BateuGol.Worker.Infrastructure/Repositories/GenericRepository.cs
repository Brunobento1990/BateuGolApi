using BateuGol.Worker.Application.Repositories;
using Data.Context;
using EFCore.BulkExtensions;

namespace BateuGol.Worker.Infrastructure.Repositories;

internal class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext AppDbContext;

    public GenericRepository(AppDbContext appDbContext)
    {
        AppDbContext = appDbContext;
    }

    public async Task AddRangeAsync(ICollection<T> entities)
    {
        await AppDbContext.BulkInsertAsync(entities);
    }

    public void UpdateRange(ICollection<T> entities)
    {
        AppDbContext.BulkUpdate(entities);
    }

    public async Task SaveChangesAsync()
    {
        await AppDbContext.BulkSaveChangesAsync();
    }
}