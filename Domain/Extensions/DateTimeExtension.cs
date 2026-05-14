using Domain.Enuns;

namespace Domain.Extensions;

public static class DateTimeExtension
{
    public static StatusJogoEnum ObterStatus(
        this DateTime dataInicioUtc,
        int duracaoMinutos = 120)
    {
        if (dataInicioUtc.NaoIniciou())
            return StatusJogoEnum.NaoIniciado;

        if (dataInicioUtc.EhAoVivo(duracaoMinutos))
            return StatusJogoEnum.AoVivo;

        return StatusJogoEnum.Finalizado;
    }

    public static bool NaoIniciou(this DateTime dataInicioUtc)
    {
        return DateTime.UtcNow < dataInicioUtc;
    }

    public static bool EhAoVivo(
        this DateTime dataInicioUtc,
        int duracaoMinutos = 120)
    {
        var agora = DateTime.Now;

        return agora >= dataInicioUtc
               && agora <= dataInicioUtc.AddMinutes(duracaoMinutos);
    }

    public static bool Finalizou(
        this DateTime dataInicioUtc,
        int duracaoMinutos = 120)
    {
        return DateTime.Now >
               dataInicioUtc.AddMinutes(duracaoMinutos);
    }
}