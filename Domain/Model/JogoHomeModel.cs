using Domain.Enuns;
using Domain.Extensions;

namespace Domain.Model;

public class JogoHomeModel
{
    public Guid Id { get; set; }
    public DateTime? Data { get; set; }
    public string? Local { get; set; }
    public string? Rodada { get; set; }
    public string? Mandante { get; set; }
    public string? Visitante { get; set; }
    public string? FotoVisitante { get; set; }
    public string? FotoMandante { get; set; }
    public string? Campeonato { get; set; }
    public int? GolsMandantes { get; set; }
    public int? GolsVisitantes { get; set; }
    public string? Placar => $"{GolsMandantes ?? 0} X {GolsVisitantes ?? 0}";
    public StatusJogoEnum? StatusJogo => Data.HasValue ? Data.Value.ObterStatus() : null;
}