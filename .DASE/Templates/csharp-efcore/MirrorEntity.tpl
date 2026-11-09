{{ include "_Header.tpl" }}
#nullable enable

namespace {{ Model.Projects.Infra }}.Persistencia.Entidades.Espelho;

/// <summary>
/// ESPELHO de <c>{{ Table.Name }}</c> (dono: {{ Table.OwnerModule }}). A entidade é <b>herdada</b>, nunca
/// redeclarada: a tabela tem um dono só, e duas classes para a mesma tabela divergiriam no primeiro
/// campo novo. O que nasce aqui é apenas a <b>configuração</b>, que mapeia a tabela e a exclui da
/// migração deste módulo — quem cria e versiona o schema é o dono.
/// </summary>
{{# A base vem com o namespace INTEIRO: espelho e original têm o MESMO nome de classe. A PASTA do
    dono depende do papel que a tabela tem LÁ: entidade em `Entidades`, lookup em `Lookups` — é o
    `SourceStereotype` que guarda o papel de origem. #}}public sealed class {{ Table.Name }} : {{ Table.OwnerModule }}.Infra.Persistencia.{{ if Table.SourceStereotype == "Lookup" }}Lookups{{ else }}Entidades{{ end }}.{{ Table.Name }};
