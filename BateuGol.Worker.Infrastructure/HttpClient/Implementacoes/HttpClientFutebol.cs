using BateuGol.Worker.Application.HttpClient.Interfaces;
using BateuGol.Worker.Application.HttpClient.Responses;
using Domain.Enuns;
using Domain.Model;

namespace BateuGol.Worker.Infrastructure.HttpClient.Implementacoes;

internal class HttpClientFutebol : IHttpClientFutebol
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HttpClientFutebol(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ICollection<ItemJogoResponse>?> ObterJogosAsync(string campeonatoId)
    {
        using var client = _httpClientFactory.CreateClient(nameof(TipoHttpClientEnum.ApiFutebol));

        var response = await client.GetAsync($"api/cbf/jogos/campeonato/{campeonatoId}");

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro ObterJogosAsync: {body}");
            return null;
        }

        var json = await response.Content.ReadAsStreamAsync();

        var bodyResponse = JsonSerializeModel.FromJson<JogoResponse>(json);

        return bodyResponse?.Jogos;
    }

    public async Task<ICollection<TimeResponse>?> ObterTimesAsync(string campeonatoId)
    {
        using var client = _httpClientFactory.CreateClient(nameof(TipoHttpClientEnum.ApiFutebol));

        var response = await client.GetAsync($"api/cbf/times/campeonato/{campeonatoId}");

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro ObterTimesAsync: {body}");
            return null;
        }

        var json = await response.Content.ReadAsStreamAsync();

        return JsonSerializeModel.FromJson<ICollection<TimeResponse>>(json);
    }
}