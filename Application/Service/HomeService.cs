using Application.Interface;
using Application.ViewModel;
using Domain.Extensions;
using Domain.Interfaces;

namespace Application.Service;

internal class HomeService : IHomeService
{
    private readonly IHomeRepository _homeRepository;

    public HomeService(IHomeRepository homeRepository)
    {
        _homeRepository = homeRepository;
    }

    public async Task<HomeViewModel> ObterAsync()
    {
        var campeonatos = await _homeRepository.CampeonatosAsync();
        var jogosDeHoje = await _homeRepository.JogosDeHojeAsync();

        return new HomeViewModel()
        {
            Campeonatos = campeonatos,
            JogosDeHojeAoVivo = jogosDeHoje
                .Where(x => x.Data.HasValue && x.Data.Value.EhAoVivo()),
            JogosDeHojeFinalizados = jogosDeHoje.Where(x => x.Data.HasValue && x.Data.Value.Finalizou()),
            JogosDeHojeNaoIniciados = jogosDeHoje.Where(x => x.Data.HasValue && x.Data.Value.NaoIniciou()),
        };
    }
}