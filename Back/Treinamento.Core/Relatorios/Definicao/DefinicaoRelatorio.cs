namespace Treinamento.Core.Relatorios.Definicao;

/// <summary>
/// O QUE um relatório é: título, colunas, quebra, total geral, orientação. Cada relatório concreto herda
/// esta classe e preenche só isso; o COMO (desenhar PDF, escrever CSV) é dos geradores, iguais para todos.
/// É o padrão <i>Template Method</i> do PDFModel do CrediSIS, separado em definição e geradores.
/// </summary>
/// <typeparam name="TLinha">O tipo de cada linha de dados (um DTO).</typeparam>
public abstract class DefinicaoRelatorio<TLinha>
{
    /// <summary>Título no cabeçalho do PDF.</summary>
    public abstract string Titulo { get; }

    /// <summary>Base do nome do arquivo baixado, sem data e sem extensão (ex.: <c>relatorio-exemplos</c>).</summary>
    public abstract string NomeArquivo { get; }

    /// <summary>As colunas, na ordem em que aparecem.</summary>
    public abstract IReadOnlyList<ColunaRelatorio<TLinha>> Colunas { get; }

    /// <summary>Quebra com subtotal no PDF; nula = sem quebra.</summary>
    public virtual QuebraRelatorio<TLinha>? Quebra => null;

    /// <summary>Linha de total geral no fim do PDF.</summary>
    public virtual bool TotalGeral => true;

    /// <summary>Orientação da folha do PDF.</summary>
    public virtual OrientacaoPagina Orientacao => OrientacaoPagina.Retrato;

    /// <summary>
    /// Confere a definição antes de gerar. Erro aqui é de quem ESCREVEU o relatório, não do usuário: por isso
    /// é exceção, com mensagem que diz qual coluna e o que corrigir.
    /// </summary>
    public void Validar()
    {
        if (Colunas.Count == 0)
            throw new InvalidOperationException($"O relatório '{Titulo}' não tem coluna nenhuma.");

        var pdf = Colunas.Where(c => c.NoPdf).ToList();
        if (pdf.Count == 0)
            throw new InvalidOperationException($"O relatório '{Titulo}' não tem coluna para o PDF (todas com NoPdf = false).");

        if (!Colunas.Any(c => c.NoCsv))
            throw new InvalidOperationException($"O relatório '{Titulo}' não tem coluna para o CSV (todas com NoCsv = false).");

        foreach (var coluna in Colunas.Where(c => c.Totalizar && !c.Numerica))
            throw new InvalidOperationException(
                $"A coluna '{coluna.Titulo}' do relatório '{Titulo}' está marcada para totalizar, mas é do tipo {coluna.Tipo}. " +
                "Só Inteiro, Decimal, Moeda e Porcentagem somam.");

        if (pdf[0].Totalizar && (Quebra is not null || TotalGeral))
            throw new InvalidOperationException(
                $"A primeira coluna do PDF do relatório '{Titulo}' ('{pdf[0].Titulo}') não pode ser totalizável: " +
                "é nela que fica o rótulo do subtotal e do total geral. Ponha uma coluna de texto antes.");
    }
}
