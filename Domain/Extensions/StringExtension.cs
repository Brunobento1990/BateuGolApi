namespace Domain.Extensions;

public static class StringExtension
{
    public static string Limitar(this string texto, int limite)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return string.Empty;
        }

        if (texto.Length > limite)
        {
            return texto[..limite];
        }

        return texto;
    }

    public static int? TentarParseInt(this string? texto)
    {
        return int.TryParse(texto, out var numero) ? numero : null;
    }

    public static string? LimitarOuNull(this string? texto, int limite)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        if (texto.Length > limite)
        {
            return texto[..limite];
        }

        return texto;
    }
}