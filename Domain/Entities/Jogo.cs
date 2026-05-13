using Domain.Extensions;

namespace Domain.Entities;

public sealed class Jogo : BaseEntity
{
    public Jogo(
        Guid id,
        DateTime dataDeCadastro,
        DateTime? dataDeAtualizacao, string? idExterno, string? rodada, string? numero, string? local,
        int? golsMandantes, int? golsVisitantes, DateTime? data, Guid mandanteId, Guid visitanteId, Guid temporadaId)
        : base(id, dataDeCadastro, dataDeAtualizacao)
    {
        IdExterno = idExterno;
        Rodada = rodada;
        Numero = numero;
        Local = local;
        GolsMandantes = golsMandantes;
        GolsVisitantes = golsVisitantes;
        Data = data;
        MandanteId = mandanteId;
        VisitanteId = visitanteId;
        TemporadaId = temporadaId;
    }

    public string? IdExterno { get; private set; }
    public string? Rodada { get; private set; }
    public string? Numero { get; private set; }
    public string? Local { get; private set; }
    public int? GolsMandantes { get; set; }
    public int? GolsVisitantes { get; set; }
    public DateTime? Data { get; private set; }
    public Guid TemporadaId { get; private set; }
    public Temporada Temporada { get; set; } = null!;
    public Guid MandanteId { get; private set; }
    public Time Mandante { get; set; } = null!;
    public Guid VisitanteId { get; private set; }
    public Time Visitante { get; set; } = null!;

    public void Editar(string? rodada, string? numero, string? local, int? golsMandantes,
        int? golsVisitantes, DateTime? data)
    {
        Rodada = rodada.LimitarOuNull(JogoConfigurationMaxLength.Rodada);
        Numero = numero.LimitarOuNull(JogoConfigurationMaxLength.Numero);
        Local = local.LimitarOuNull(JogoConfigurationMaxLength.Local);
        GolsMandantes = golsMandantes;
        GolsVisitantes = golsVisitantes;
        Data = data;
        DataDeAtualizacao = DateTime.Now;
    }

    public static Jogo Novo(string? idExterno, string? rodada, string? numero, string? local, int? golsMandantes,
        int? golsVisitantes, DateTime? data, Guid mandanteId, Guid visitanteId, Guid temporadaId)
    {
        return new Jogo(
            id: Guid.NewGuid(),
            dataDeCadastro: DateTime.Now,
            dataDeAtualizacao: null,
            idExterno: idExterno.LimitarOuNull(JogoConfigurationMaxLength.IdExterno),
            rodada: rodada.LimitarOuNull(JogoConfigurationMaxLength.Rodada),
            numero: numero.LimitarOuNull(JogoConfigurationMaxLength.Numero),
            local: local.LimitarOuNull(JogoConfigurationMaxLength.Local),
            golsMandantes: golsMandantes,
            golsVisitantes: golsVisitantes,
            data: data,
            mandanteId: mandanteId,
            visitanteId: visitanteId,
            temporadaId: temporadaId);
    }
}

public static class JogoConfigurationMaxLength
{
    public static int IdExterno = 50;
    public static int Rodada = 50;
    public static int Numero = 50;
    public static int Local = 255;
}