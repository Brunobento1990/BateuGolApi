using BateuGol.Worker.Application.HttpClient.Responses;

namespace BateuGol.Worker.Application.HttpClient.Interfaces;

public interface IHttpClientFutebol
{
    Task<ICollection<ItemJogoResponse>?> ObterJogosAsync(string campeonatoId);
    Task<ICollection<TimeResponse>?> ObterTimesAsync(string campeonatoId);
}