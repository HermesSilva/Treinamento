using Treinamento.Core.Relatorios.Definicao;

namespace Treinamento.Core.Test.Unit.Relatorios.Apoio;

/// <summary>Definição de teste: quebra por Grupo, totaliza Quantidade e Valor.</summary>
public sealed class RelatorioTeste(bool pComQuebra = true, OrientacaoPagina pOrientacao = OrientacaoPagina.Retrato) : DefinicaoRelatorio<LinhaTeste>
{
    public override string Titulo => "Relatório de teste";
    public override string NomeArquivo => "relatorio-teste";
    public override OrientacaoPagina Orientacao => pOrientacao;

    public override IReadOnlyList<ColunaRelatorio<LinhaTeste>> Colunas { get; } =
    [
        new() { Titulo = "Grupo", Tipo = TipoColuna.Texto, Valor = l => l.Grupo, NoPdf = !pComQuebra },
        new() { Titulo = "Nome", Tipo = TipoColuna.Texto, Valor = l => l.Nome, Largura = 4 },
        new() { Titulo = "Quando", Tipo = TipoColuna.DataHora, Valor = l => l.Quando, Largura = 2 },
        new() { Titulo = "Qtd", Tipo = TipoColuna.Inteiro, Valor = l => l.Quantidade, Totalizar = true },
        new() { Titulo = "Valor", Tipo = TipoColuna.Moeda, Valor = l => l.Valor, Largura = 2, Totalizar = true },
    ];

    public override QuebraRelatorio<LinhaTeste>? Quebra => pComQuebra ? new() { Titulo = "Grupo", Chave = l => l.Grupo } : null;
}
