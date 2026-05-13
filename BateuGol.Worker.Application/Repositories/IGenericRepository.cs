namespace BateuGol.Worker.Application.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task AddRangeAsync(ICollection<T> entities);
    void UpdateRange(ICollection<T> entities);
    Task SaveChangesAsync();
}