using Modulo.Common.Contratos;

using Treinamento.Core.Relatorios.Definicao;

namespace Modulo.Service.Relatorios;

/// <summary>
/// O relatório "Exemplos por situação": quebra por SITUAÇÃO, com subtotal de preço e quantidade por grupo
/// e total geral. É SÓ a descrição — quem desenha o PDF e escreve o CSV é o motor (Treinamento.Core.Relatorios).
/// </summary>
/// <remarks>
/// A coluna "Situação" é a chave da quebra. No PDF ela já aparece no título de cada grupo, então fica
/// fora da tabela (<c>NoPdf = false</c>); no CSV, que é linear, ela vem em toda linha — é o que permite
/// filtrar e fazer tabela dinâmica no Excel.
/// </remarks>
public sealed class RelatorioExemplosDefinicao : DefinicaoRelatorio<ExemploRelatorioLinha>
{
    public override string Titulo => "Exemplos por situação";

    public override string NomeArquivo => "relatorio-exemplos-por-situacao";

    public override IReadOnlyList<ColunaRelatorio<ExemploRelatorioLinha>> Colunas { get; } =
    [
        new() { Titulo = "Situação", Tipo = TipoColuna.Texto, Valor = l => l.Situacao, NoPdf = false },
        new() { Titulo = "Nome", Tipo = TipoColuna.Texto, Valor = l => l.Nome, Largura = 5 },
        new() { Titulo = "Criado em", Tipo = TipoColuna.DataHora, Valor = l => l.CriadoEm, Largura = 2 },
        new() { Titulo = "Preço", Tipo = TipoColuna.Moeda, Valor = l => l.Preco, Largura = 2, Totalizar = true },
    ];

    public override QuebraRelatorio<ExemploRelatorioLinha> Quebra { get; } = new() { Titulo = "Situação", Chave = l => l.Situacao };
}
