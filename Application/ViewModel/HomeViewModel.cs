using Domain.Model;

namespace Application.ViewModel;

public class HomeViewModel
{
    public IEnumerable<CampeonatoModel> Campeonatos { get; set; } = [];
    public IEnumerable<JogoHomeModel> JogosDeHojeNaoIniciados { get; set; } = [];
    public IEnumerable<JogoHomeModel> JogosDeHojeAoVivo { get; set; } = [];
    public IEnumerable<JogoHomeModel> JogosDeHojeFinalizados { get; set; } = [];
}