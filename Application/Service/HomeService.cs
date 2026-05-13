using Application.Interface;
using Application.ViewModel;

namespace Application.Service;

internal class HomeService : IHomeService
{
    public Task<IEnumerable<HomeViewModel>> ObterAsync()
        => Task.FromResult<IEnumerable<HomeViewModel>>([]);
}