using Domain.Entities;

namespace BateuGol.Worker.Application.Repositories;

public interface ITimeRepository : IGenericRepository<Time>
{
    Task<IDictionary<string, Time>> ObterPorIdsExternosAsync(IEnumerable<string> ids);
    Task<Time?> ObterPorIdExternoAsync(string idExterno);
}