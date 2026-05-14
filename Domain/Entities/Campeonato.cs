namespace Domain.Entities;

public sealed class Campeonato : BaseEntity
{
    public Campeonato(
        Guid id, 
        DateTime dataDeCadastro, 
        DateTime? dataDeAtualizacao, string descricao, string? idExterno, string? urlFoto, bool ativo) 
            : base(id, dataDeCadastro, dataDeAtualizacao)
    {
        Descricao = descricao;
        IdExterno = idExterno;
        UrlFoto = urlFoto;
        Ativo = ativo;
    }

    public string Descricao { get; private set; }
    public string? IdExterno { get; private set; }
    public string? UrlFoto { get; private set; }
    public bool Ativo { get; private set; }
    public ICollection<Temporada> Temporadas { get; set; } = [];
}