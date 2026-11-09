{{ include "_Header.tpl" }}
#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using {{ Model.Projects.Common }}.Lookups;

namespace {{ Model.Projects.Infra }}.Persistencia.Configurations;

/// <summary>
/// Base das configurações de tabela-lookup do módulo {{ Model.Module }} — EF Core padrão.
/// Tabela própria, PK = código do enum (Int16), coluna <c>Valor</c> = <c>Description</c> pt-BR do
/// enum e seed determinístico a partir do enum.
///
/// <para>
/// O seed sair <b>do enum</b>, e não de uma lista à parte, é o que impede a tabela e o código de
/// divergirem: código novo entra no enum e chega ao banco pela migração seguinte.
/// </para>
///
/// <para>
/// Quando a entidade declara a propriedade <c>Sigla</c>, ela é semeada com o atributo de sigla do
/// membro. Membro sem acrônimo grava string vazia.
/// </para>
/// </summary>
public abstract class {{ Model.Prefix }}LookupConfiguration<TEntidade, TEnum> : IEntityTypeConfiguration<TEntidade>
    where TEntidade : class, new()
    where TEnum : struct, Enum
{
    protected abstract string NomeChave { get; }

    /// <summary>Tamanho da coluna <c>Valor</c>. Virtual: a concreta sobrescreve quando a descrição não cabe.</summary>
    protected virtual int TamanhoValor => 120;

    public void Configure(EntityTypeBuilder<TEntidade> pBuilder)
    {
        pBuilder.ToTable(typeof(TEntidade).Name);
        pBuilder.HasKey(NomeChave);
        pBuilder.Property(NomeChave).ValueGeneratedNever();
        pBuilder.Property("Valor").HasMaxLength(TamanhoValor).IsRequired();

        var propChave = typeof(TEntidade).GetProperty(NomeChave)!;
        var propValor = typeof(TEntidade).GetProperty("Valor")!;
        var propSigla = typeof(TEntidade).GetProperty("Sigla");

        if (propSigla is not null)
            pBuilder.Property("Sigla").HasMaxLength(20).IsRequired();

        var linhas = new List<object>();
        foreach (var valor in Enum.GetValues<TEnum>())
        {
            var linha = new TEntidade();
            propChave.SetValue(linha, valor);
            propValor.SetValue(linha, {{ Model.Prefix }}LookupSuporte.Descricao(valor));
            propSigla?.SetValue(linha, {{ Model.Prefix }}LookupSuporte.Sigla(valor));
            linhas.Add(linha);
        }

        pBuilder.HasData(linhas);
    }
}
