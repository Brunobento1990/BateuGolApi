using Application.ViewModel;

namespace Application.Interface;

public interface IHomeService
{
    Task<HomeViewModel> ObterAsync();
}