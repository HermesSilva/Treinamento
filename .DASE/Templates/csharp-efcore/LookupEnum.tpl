{{ include "_Header.tpl" }}
#nullable enable

using System.ComponentModel;

namespace {{ Model.Projects.Common }}.Lookups;

{{~ if Table.Description ~}}
/// <summary>{{ Table.Description }}</summary>
{{~ end ~}}
public enum {{ Table.Name }} : {{ Table.PK.BaseType }}
{
{{# A Description é o nome POR EXTENSO (coluna Valor); a sigla é o acrônimo da coluna Sigla, e vai
    no atributo de sigla do módulo (gerado em LookupSuporte.tpl). Membro sem acrônimo não recebe o
    atributo: a sigla resolve para vazio. #}}{{~ for R in Table.Seed ~}}
    {{ if R.Raw["Sigla"] }}[{{ Model.Prefix }}Sigla("{{ R.Raw["Sigla"] | escape }}")] {{ end }}[Description("{{ R.Raw["Valor"] | escape }}")] {{ if R.Member }}{{ R.Member }}{{ else }}{{ R.Raw["Valor"] | pascal }}{{ end }} = {{ R.Raw[Table.PK.Name] }}{{ if !for.last }},{{ end }}
{{~ end ~}}
}
