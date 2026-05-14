namespace Domain.Model;

public class CampeonatoModel
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? UrlFoto { get; set; }
}