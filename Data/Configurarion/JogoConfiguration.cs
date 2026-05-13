using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurarion;

internal class JogoConfiguration : BaseEntityConfiguration<Jogo>
{
    public override void Configure(EntityTypeBuilder<Jogo> builder)
    {
        builder.Property(x => x.IdExterno)
            .HasMaxLength(JogoConfigurationMaxLength.IdExterno);

        builder.Property(x => x.Rodada)
            .HasMaxLength(JogoConfigurationMaxLength.Rodada);

        builder.Property(x => x.Numero)
            .HasMaxLength(JogoConfigurationMaxLength.Numero);

        builder.Property(x => x.Local)
            .HasMaxLength(JogoConfigurationMaxLength.Local);

        builder.Property(x => x.Local)
            .HasMaxLength(JogoConfigurationMaxLength.Local);

        builder.HasIndex(x => x.IdExterno).IsUnique();
        builder.HasIndex(x => x.Data);

        base.Configure(builder);
    }
}