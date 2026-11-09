namespace Treinamento.Core.Relatorios.Definicao;

/// <summary>
/// Uma coluna do relatório: o título, o tipo do dado e DE ONDE o valor sai (<see cref="Valor"/>, um seletor
/// sobre a linha). A mesma coluna serve ao PDF e ao CSV.
/// </summary>
/// <typeparam name="TLinha">O tipo de cada linha de dados (um DTO).</typeparam>
/// <remarks>
/// No CrediSIS, a linha era um <c>object?[]</c> e a coluna se ligava ao dado pela POSIÇÃO: trocar a ordem de
/// uma coluna trocava silenciosamente os valores. Aqui a coluna diz o que lê (<c>l =&gt; l.Preco</c>), e o
/// compilador confere.
/// </remarks>
public sealed class ColunaRelatorio<TLinha>
{
    /// <summary>Título no cabeçalho da tabela do PDF e na primeira linha do CSV.</summary>
    public required string Titulo { get; init; }

    /// <summary>Tipo do dado: define formato, alinhamento e se pode totalizar.</summary>
    public required TipoColuna Tipo { get; init; }

    /// <summary>De onde sai o valor da coluna, para cada linha.</summary>
    public required Func<TLinha, object?> Valor { get; init; }

    /// <summary>Peso da largura no PDF (proporcional às outras colunas). Padrão 1.</summary>
    public float Largura { get; init; } = 1f;

    /// <summary>Somar esta coluna nos subtotais e no total geral do PDF. Só para tipos numéricos.</summary>
    public bool Totalizar { get; init; }

    /// <summary>A coluna aparece no PDF. Desligue para a coluna da quebra, que no PDF já vira o título do grupo.</summary>
    public bool NoPdf { get; init; } = true;

    /// <summary>A coluna aparece no CSV.</summary>
    public bool NoCsv { get; init; } = true;

    /// <summary>Troca o alinhamento padrão do tipo.</summary>
    public AlinhamentoColuna? Alinhamento { get; init; }

    /// <summary>Alinhamento efetivo: o informado, ou o padrão do tipo (texto à esquerda, o resto à direita).</summary>
    public AlinhamentoColuna AlinhamentoEfetivo => Alinhamento ?? (Tipo == TipoColuna.Texto ? AlinhamentoColuna.Esquerda : AlinhamentoColuna.Direita);

    /// <summary>Se o tipo é numérico (pode totalizar).</summary>
    public bool Numerica => Tipo is TipoColuna.Inteiro or TipoColuna.Decimal or TipoColuna.Moeda or TipoColuna.Porcentagem;
}
