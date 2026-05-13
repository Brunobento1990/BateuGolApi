using Domain.Extensions;

namespace Domain.Entities;

public sealed class Time : BaseEntity
{
    public Time(
        Guid id,
        DateTime dataDeCadastro,
        DateTime? dataDeAtualizacao, string nome, string? urlEscudo, string? idExterno)
        : base(id, dataDeCadastro, dataDeAtualizacao)
    {
        Nome = nome;
        UrlEscudo = urlEscudo;
        IdExterno = idExterno;
    }

    public string Nome { get; private set; }
    public string? UrlEscudo { get; private set; }
    public string? IdExterno { get; private set; }

    public void Editar(string nome, string? urlEscudo)
    {
        Nome = nome.Limitar(TimeConfigurationMaxLength.Nome);
        UrlEscudo = urlEscudo.LimitarOuNull(TimeConfigurationMaxLength.UrlEscudo);
        DataDeAtualizacao = DateTime.Now;
    }

    public static Time Novo(string nome, string? urlEscudo, string? idExterno)
    {
        return new Time(id: Guid.NewGuid(), dataDeCadastro: DateTime.Now,
            urlEscudo: urlEscudo.LimitarOuNull(TimeConfigurationMaxLength.UrlEscudo), dataDeAtualizacao: null,
            nome: nome.Limitar(TimeConfigurationMaxLength.Nome),
            idExterno: idExterno.LimitarOuNull(TimeConfigurationMaxLength.IdExterno));
    }
}

public static class TimeConfigurationMaxLength
{
    public static int Nome = 255;
    public static int UrlEscudo = 255;
    public static int IdExterno = 50;
}