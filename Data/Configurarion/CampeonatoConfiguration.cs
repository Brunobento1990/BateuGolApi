using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurarion;

internal class CampeonatoConfiguration : BaseEntityConfiguration<Campeonato>
{
    public override void Configure(EntityTypeBuilder<Campeonato> builder)
    {
        builder.Property(x => x.Descricao)
            .IsRequired()
            .HasMaxLength(CampeonatoConfigurationMaxLength.Descricao);

        builder.Property(x => x.IdExterno)
            .HasMaxLength(CampeonatoConfigurationMaxLength.IdExterno);

        builder.Property(x => x.UrlFoto)
            .HasMaxLength(CampeonatoConfigurationMaxLength.UrlFoto);

        builder.HasIndex(x => x.IdExterno).IsUnique();
        builder.HasIndex(x => x.Ativo);

        base.Configure(builder);
    }
}

public static class CampeonatoConfigurationMaxLength
{
    public static int Descricao = 255;
    public static int UrlFoto = 255;
    public static int IdExterno = 50;
}