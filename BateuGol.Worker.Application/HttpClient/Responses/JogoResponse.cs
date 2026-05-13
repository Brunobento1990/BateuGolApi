namespace BateuGol.Worker.Application.HttpClient.Responses;

public class JogoResponse
{
    public ICollection<ItemJogoResponse>? Jogos { get; set; }
}

public class ItemJogoResponse
{
    public string Id_jogo { get; set; } = string.Empty;
    public string? Rodada { get; set; }
    public string? Num_jogo { get; set; }
    public string? Local { get; set; }
    public string? Data { get; set; }
    public string? Hora { get; set; }
    public TimeJogoResponse? Mandante { get; set; }
    public TimeJogoResponse? Visitante { get; set; }
}

public class TimeJogoResponse
{
    public string Id { get; set; } = string.Empty;
    public string? Gols { get; set; }
}