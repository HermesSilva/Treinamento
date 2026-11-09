{{ include "_Header.tpl" }}
#nullable enable

using {{ Model.Projects.Common }}.Lookups;

namespace {{ Model.Projects.Infra }}.Persistencia.Entidades;

{{# A classe-mãe é a tabela declarada em `Inheritance`. Vindo de OUTRO módulo, ela sai com o
    namespace INTEIRO: este arquivo não tem `using` para o módulo alheio, e o nome curto ou não
    resolveria ou pegaria um homônimo daqui. Sem herança declarada, vale a base GERADA do próprio
    módulo (EntidadeBase.tpl), com as colunas de auditoria. #}}public partial class {{ Table.Name }} : {{ if Table.Inheritance }}{{ if Table.BaseModule }}{{ Table.BaseModule }}.Infra.Persistencia.Entidades.{{ end }}{{ Table.Inheritance }}{{ else }}{{ Model.Prefix }}EntidadeAuditavel{{ end }}
{
{{# Campo da tabela MÃE não se repete na filha: ele já chega pela herança, e redeclará-lo
    esconderia o membro herdado (CS0108). Por isso o laço é sobre `Table.OwnFields`. #}}{{# CAMPO COM DEFAULT NASCE COM O DEFAULT: sem isto, a propriedade nasce no valor do CLR (0 para
    enum) e "não informado" fica indistinguível de "informado como zero". O par desta linha é o
    HasSentinel do Configuration.tpl. #}}{{~ for F in Table.OwnFields ~}}
{{~ if F.Description ~}}
    /// <summary>{{ F.Description }}</summary>
{{~ end ~}}
    public {{ if F.LookupEnum }}{{ F.LookupEnum }}{{ else }}{{ F.Type }}{{ end }} {{ F.Name }} { get; set; }{{ if F.Init }} = {{ F.Init }};{{ else if F.DefaultValue }} = {{ F.DefaultValue | strip_prefix "=" }};{{ end }}
{{~ end ~}}
{{# NAVEGAÇÃO OPT-IN: sai SÓ na FK cuja referência declara `NavigationName`. Anulável porque quem a
    preenche é o EF no carregamento (Include), não o construtor. #}}{{~ for F in Table.OwnFields ~}}
{{~ if F.IsForeignKey && F.NavigationName ~}}

    /// <summary>Navegação para <see cref="{{ F.TargetTable }}"/>, pela chave <c>{{ F.Name }}</c>.</summary>
    public {{ F.TargetTable }}? {{ F.NavigationName }} { get; set; }
{{~ end ~}}
{{~ end ~}}
}
