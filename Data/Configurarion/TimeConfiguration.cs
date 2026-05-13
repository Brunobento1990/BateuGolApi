using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurarion;

internal class TimeConfiguration : BaseEntityConfiguration<Time>
{
    public override void Configure(EntityTypeBuilder<Time> builder)
    {
        builder.Property(x => x.Nome)
            .IsRequired()
            .HasMaxLength(TimeConfigurationMaxLength.Nome);

        builder.Property(x => x.IdExterno)
            .HasMaxLength(TimeConfigurationMaxLength.IdExterno);

        builder.Property(x => x.UrlEscudo)
            .HasMaxLength(TimeConfigurationMaxLength.UrlEscudo);

        builder.HasIndex(x => x.IdExterno).IsUnique();

        base.Configure(builder);
    }
}