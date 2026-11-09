{{ include "_Header.tpl" }}
#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using {{ Model.Projects.Common }}.Lookups;
using {{ Model.Projects.Infra }}.Persistencia.Entidades;
{{# A FK pode apontar um ESPELHO de outro módulo, cuja classe vive em Entidades.Espelho. O `using`
    só sai quando há espelho: em módulo sem nenhum, o namespace não existe e não compilaria. #}}{{~ if Model.Mirrors | count ~}}
using {{ Model.Projects.Infra }}.Persistencia.Entidades.Espelho;
{{~ end ~}}

namespace {{ Model.Projects.Infra }}.Persistencia.Configurations;

public sealed class {{ Table.Name }}Configuration : {{ Model.Prefix }}BaseConfiguration<{{ Table.Name }}>
{
    public override void Configure(EntityTypeBuilder<{{ Table.Name }}> pBuilder)
    {
        pBuilder.ToTable(nameof({{ Table.Name }}));
{{~ if Table.PK ~}}
        pBuilder.HasKey(e => e.{{ Table.PK.Name }});
{{~ end ~}}

{{# EF CORE PADRÃO: `F.ColumnType` é um FRAGMENTO FLUENTE vindo de .DASE/ORM.Types.json
    (".HasMaxLength(120)", ".HasPrecision(18, 2)" ou vazio). Não há HasColumnType com tipo cravado:
    o provedor escolhe a coluna por convenção, e o modelo só declara as facetas (tamanho, precisão,
    obrigatoriedade, default). Trocar de provedor não exige regerar nada.

    DEFAULT DE BANCO ANDA COM HasSentinel: o sentinel é o valor que o EF trata como "não preenchido".
    Por omissão é o default do CLR (0 para enum) — e um Inativo = 0 numa coluna com default Ativo
    gravaria ATIVO, calado. Sentinel igual ao default elimina o caso. #}}{{~ for F in Table.OwnFields ~}}
        pBuilder.Property(e => e.{{ F.Name }}){{ F.ColumnType }}{{ if F.IsPrimaryKey && Table.PKValueGeneratedNever }}.ValueGeneratedNever(){{ end }}{{ if F.IsRequired && !F.IsPrimaryKey && F.BaseType == "string" }}.IsRequired(){{ end }}{{ if F.DefaultValue }}.HasDefaultValue({{ F.DefaultValue | strip_prefix "=" }}).HasSentinel({{ F.DefaultValue | strip_prefix "=" }}){{ end }};
{{~ end ~}}
{{~ if Table.ForeignKeys | count ~}}

{{~ for F in Table.ForeignKeys ~}}
{{~ if F.LookupEnum ~}}
{{# FK para lookup: o alvo está em `Model.Lookups` (própria, em Persistencia/Lookups) OU em
    `Model.Mirrors` (espelhada, em Persistencia/Entidades/Espelho) — nunca nos dois. Cada laço emite
    a linha no seu caso, e exatamente um deles casa. #}}{{~ for L in Model.Lookups ~}}
{{~ if L.Name == F.TargetTable ~}}
        pBuilder.HasOne<{{ Model.Projects.Infra }}.Persistencia.Lookups.{{ F.TargetTable }}>().WithMany().HasForeignKey(e => e.{{ F.Name }});
{{~ end ~}}
{{~ end ~}}
{{~ for M in Model.Mirrors ~}}
{{~ if M.Name == F.TargetTable ~}}
        pBuilder.HasOne<{{ Model.Projects.Infra }}.Persistencia.Entidades.Espelho.{{ F.TargetTable }}>().WithMany().HasForeignKey(e => e.{{ F.Name }});
{{~ end ~}}
{{~ end ~}}
{{~ else if F.IsOneToOne ~}}
        pBuilder.HasOne{{ if F.NavigationName }}(e => e.{{ F.NavigationName }}){{ else }}<{{ F.TargetTable }}>(){{ end }}.WithOne().HasForeignKey<{{ Table.Name }}>(e => e.{{ F.Name }});
{{~ else ~}}
        pBuilder.HasOne{{ if F.NavigationName }}(e => e.{{ F.NavigationName }}){{ else }}<{{ F.TargetTable }}>(){{ end }}.WithMany().HasForeignKey(e => e.{{ F.Name }});
{{~ end ~}}
{{~ end ~}}
{{~ end ~}}
{{~ if Table.Indexes | count ~}}

{{~ for IX in Table.Indexes ~}}
        pBuilder.HasIndex({{ if IX.Fields | count > 1 }}e => new { {{ for C in IX.Fields }}e.{{ C }}{{ if !for.last }}, {{ end }}{{ end }} }{{ else }}e => e.{{ IX.Fields | first }}{{ end }}){{ if IX.IsUnique }}.IsUnique(){{ end }}{{ if IX.Filter }}.HasFilter({{ IX.Filter }}){{ end }};
{{~ end ~}}
{{~ end ~}}
{{# LINHA-SENTINELA (chave 0 em coluna de identidade) fica FORA do HasData: o EF recusa seed com
    chave 0 gerada pelo banco ("a non-zero value is required"). Tabela cuja chave NÃO é gerada pelo
    banco não tem esse impedimento. O seed sai como ARRAY para a vírgula final ser legal em C#. #}}{{~ if Table.Seed | count ~}}

        pBuilder.HasData(new {{ Table.Name }}[]
        {
{{~ for R in Table.Seed ~}}
{{~ if !(Table.PK && !Table.PKValueGeneratedNever && R.Raw[Table.PK.Name] == "0") ~}}
            new {{ Table.Name }}
            {
{{~ for C in Table.Fields ~}}
{{~ if R.Values[C.Name] ~}}
                {{ C.Name }} = {{ if C.LookupEnum }}({{ C.LookupEnum }}){{ end }}{{ R.Values[C.Name] }},
{{~ end ~}}
{{~ end ~}}
            },
{{~ end ~}}
{{~ end ~}}
        });
{{~ end ~}}

        ConfigurarAuditoria(pBuilder);
    }
}
