{{ include "_Header.tpl" }}
#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using {{ Model.Projects.Infra }}.Persistencia.Entidades;

namespace {{ Model.Projects.Infra }}.Persistencia.Configurations;

/// <summary>
/// Base das configurações de entidade de domínio do módulo {{ Model.Module }} — EF Core padrão
/// (<see cref="IEntityTypeConfiguration{TEntity}"/>). As configurações geradas chamam
/// <see cref="ConfigurarAuditoria"/> ao fim do <c>Configure</c>: as quatro colunas vêm de
/// <see cref="{{ Model.Prefix }}EntidadeAuditavel"/>.
/// </summary>
public abstract class {{ Model.Prefix }}BaseConfiguration<TEntidade> : IEntityTypeConfiguration<TEntidade>
    where TEntidade : {{ Model.Prefix }}EntidadeAuditavel
{
    public abstract void Configure(EntityTypeBuilder<TEntidade> pBuilder);

    protected static void ConfigurarAuditoria(EntityTypeBuilder<TEntidade> pBuilder)
    {
        pBuilder.Property(e => e.DataCriacao).IsRequired();
        pBuilder.Property(e => e.DataAlteracao).IsRequired();
        pBuilder.Property(e => e.UsuarioCriacaoID).IsRequired();
        pBuilder.Property(e => e.UsuarioAlteracaoID).IsRequired();
    }
}
