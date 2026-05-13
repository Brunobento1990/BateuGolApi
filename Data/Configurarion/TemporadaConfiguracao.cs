using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurarion;

internal class TemporadaConfiguracao : BaseEntityConfiguration<Temporada>
{
    public override void Configure(EntityTypeBuilder<Temporada> builder)
    {
        builder.Property(x => x.Descricao)
            .IsRequired()
            .HasMaxLength(TemporadaConfigurationMaxLength.Descricao);

        builder.HasIndex(x => new { x.CampeonatoId, x.Atual })
            .HasFilter("\"Atual\" = true")
            .IsUnique();

        base.Configure(builder);
    }
}

public static class TemporadaConfigurationMaxLength
{
    public static int Descricao = 255;
}