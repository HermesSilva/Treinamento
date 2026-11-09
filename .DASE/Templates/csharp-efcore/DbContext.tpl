{{ include "_Header.tpl" }}
#nullable enable

using Microsoft.EntityFrameworkCore;

using {{ Model.Projects.Infra }}.Persistencia.Entidades;
{{~ if Model.Mirrors | count ~}}
using {{ Model.Projects.Infra }}.Persistencia.Entidades.Espelho;
{{~ end ~}}

namespace {{ Model.Projects.Infra }}.Persistencia;

{{# Parte GERADA do DbContext (EF Core padrão). O construtor, o OnModelCreating e o SaveChanges
    ficam no arquivo parcial escrito à mão ({{ Model.Prefix }}DBContext.cs), que herda de DbContext. #}}
public sealed partial class {{ Model.Prefix }}DBContext
{
    // ── Entidades de domínio ──────────────────────────────────────────────────
{{~ for T in Model.Entities ~}}
    public DbSet<{{ T.Name }}> {{ T.Name }} => Set<{{ T.Name }}>();
{{~ end ~}}
{{~ if Model.Mirrors | count ~}}

    // ── Espelhos de outros módulos: entidade HERDADA do dono, tabela fora da migração ──
{{~ for T in Model.Mirrors ~}}
    public DbSet<{{ T.Name }}> {{ T.Name }} => Set<{{ T.Name }}>();
{{~ end ~}}
{{~ end ~}}

    // ── Tabelas-lookup: DbSets de primeira classe, utilizáveis em selects/joins ──
{{~ for T in Model.Lookups ~}}
    public DbSet<{{ Model.Projects.Infra }}.Persistencia.Lookups.{{ T.Name }}> {{ T.Name }} => Set<{{ Model.Projects.Infra }}.Persistencia.Lookups.{{ T.Name }}>();
{{~ end ~}}

    /// <summary>
    /// Parte gerada do OnModelCreating. Chamada pelo arquivo parcial escrito à mão, que decide a
    /// ordem em relação ao resto da configuração do contexto.
    /// </summary>
    private void ConfigurarModeloGerado(ModelBuilder pBuilder)
    {
{{~ if Model.Mirrors | count ~}}
        // As entidades espelhadas HERDAM a classe do dono. O EF, ao mapear uma classe derivada, sobe
        // até a RAIZ da hierarquia e a trata como entidade (TPH, com discriminador na tabela ALHEIA).
        // Ignorar a base corta isso pela raiz.
{{~ for T in Model.Mirrors ~}}
        pBuilder.Ignore<{{ T.OwnerModule }}.Infra.Persistencia.{{ if T.SourceStereotype == "Lookup" }}Lookups{{ else }}Entidades{{ end }}.{{ T.Name }}>();
{{~ end ~}}

{{~ end ~}}
        pBuilder.ApplyConfigurationsFromAssembly(typeof({{ Model.Prefix }}DBContext).Assembly);
    }
}
