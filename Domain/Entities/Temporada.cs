namespace Domain.Entities;

public sealed class Temporada : BaseEntity
{
    public Temporada(
        Guid id, 
        DateTime dataDeCadastro, 
        DateTime? dataDeAtualizacao, Guid campeonatoId, string descricao, bool atual, short anoInicio, short? anoFim) 
            : base(id, dataDeCadastro, dataDeAtualizacao)
    {
        CampeonatoId = campeonatoId;
        Descricao = descricao;
        Atual = atual;
        AnoInicio = anoInicio;
        AnoFim = anoFim;
    }

    public Guid CampeonatoId { get; private set; }
    public Campeonato Campeonato { get; set; } = null!;
    public string Descricao { get; private set; }
    public bool Atual{ get; private set; }
    public short AnoInicio { get; private set; }
    public short? AnoFim { get; private set; }
}