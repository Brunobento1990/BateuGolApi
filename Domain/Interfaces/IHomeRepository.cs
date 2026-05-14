using Domain.Model;

namespace Domain.Interfaces;

public interface IHomeRepository
{
    Task<ICollection<CampeonatoModel>> CampeonatosAsync();
    Task<ICollection<JogoHomeModel>> JogosDeHojeAsync();
}