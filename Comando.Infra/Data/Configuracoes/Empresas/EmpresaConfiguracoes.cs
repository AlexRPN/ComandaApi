
using Comanda.Dominio.Empresas.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Comanda.Infra.Data.Configuracoes.Empresas
{
    public class EmpresaConfiguracoes : IEntityTypeConfiguration<Empresa>
    {
        public void Configure(EntityTypeBuilder<Empresa> builder)
        {
            builder.Property(x => x.Slug)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.HasIndex(x => x.Slug)
                   .IsUnique();
        }
    }
}
