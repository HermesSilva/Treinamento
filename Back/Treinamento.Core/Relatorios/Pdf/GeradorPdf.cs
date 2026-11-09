using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Event;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

using Treinamento.Core.Relatorios.Definicao;
using Treinamento.Core.Relatorios.Formatacao;

namespace Treinamento.Core.Relatorios.Pdf;

/// <summary>
/// Gera o PDF de um relatório com o iText: cabeçalho, tabela com títulos repetidos em toda página, QUEBRA
/// por grupo com SUBTOTAL, TOTAL GERAL e rodapé "Página X de Y".
/// </summary>
/// <remarks>
/// Layout de uma página:
/// <code>
/// ┌──────────────────────────────────────────────────────────┐
/// │ Treinamento                                  09/11/2026  │  cabeçalho
/// │ Exemplos por situação                             14:32  │
/// │ Filtros: Situação: Ativo                                 │
/// ├──────────────────────────────────────────────────────────┤
/// │ Nome                 │ Criado em        │         Preço  │  títulos (repetem a cada página)
/// │ Situação: Ativo                                          │  título do grupo (quebra)
/// │ Borracha             │ 09/11/2026 10:00 │       R$ 1,99  │  linhas
/// │ Caneta               │ 09/11/2026 10:05 │       R$ 3,50  │
/// │ Subtotal Ativo — 2 registros            │       R$ 5,49  │  subtotal do grupo
/// │ …                                                        │
/// │ Total geral — 3 registros               │       R$ 6,49  │  total geral
/// └──────────────────────────────────────────────────────────┘
///   Gerado em 09/11/2026 14:32                Página 1 de 1    rodapé
/// </code>
/// </remarks>
public static class GeradorPdf
{
    public static ArquivoRelatorio Gerar<TLinha>(DefinicaoRelatorio<TLinha> pDefinicao, IReadOnlyList<TLinha> pLinhas, CabecalhoRelatorio pCabecalho)
    {
        pDefinicao.Validar();

        using var memoria = new MemoryStream();
        var tamanho = pDefinicao.Orientacao == OrientacaoPagina.Paisagem ? PageSize.A4.Rotate() : PageSize.A4;

        using (var pdf = new PdfDocument(new PdfWriter(memoria)))
        {
            pdf.GetDocumentInfo().SetTitle(pDefinicao.Titulo).SetCreator(EstiloPdf.NomeSistema);

            var normal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            var negrito = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            var rodape = new RodapePaginacao(normal, pCabecalho.GeradoEm);
            pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, rodape);

            using var documento = new Document(pdf, tamanho);
            documento.SetMargins(EstiloPdf.Margem, EstiloPdf.Margem, EstiloPdf.Margem + EstiloPdf.AlturaRodape, EstiloPdf.Margem);

            var largura = tamanho.GetWidth() - 2 * EstiloPdf.Margem;
            documento.Add(Cabecalho(pDefinicao.Titulo, pCabecalho, largura, normal, negrito));
            documento.Add(new Tabela<TLinha>(pDefinicao, largura, normal, negrito).Montar(pLinhas));

            rodape.PreencherTotal(pdf);
        }

        return new ArquivoRelatorio(memoria.ToArray(), ArquivoRelatorio.TipoPdf, $"{pDefinicao.NomeArquivo}-{pCabecalho.GeradoEm:yyyyMMdd-HHmmss}.pdf");
    }

    private static Table Cabecalho(string pTitulo, CabecalhoRelatorio pCabecalho, float pLargura, PdfFont pNormal, PdfFont pNegrito)
    {
        var tabela = new Table(new[] { pLargura * 0.75f, pLargura * 0.25f })
            .SetWidth(pLargura)
            .SetMarginBottom(8f)
            .SetBorderBottom(new SolidBorder(EstiloPdf.Destaque, 1.5f));

        var esquerda = new Cell().SetBorder(Border.NO_BORDER).SetPaddingBottom(6f)
            .Add(Texto(EstiloPdf.NomeSistema, pNegrito, EstiloPdf.FonteSistema, EstiloPdf.Destaque))
            .Add(Texto(pTitulo, pNegrito, EstiloPdf.FonteTitulo, EstiloPdf.Primaria))
            .Add(Texto(string.IsNullOrWhiteSpace(pCabecalho.Filtros) ? "Filtros: nenhum (todos os registros)" : $"Filtros: {pCabecalho.Filtros}",
                       pNormal, EstiloPdf.FonteSubtitulo, EstiloPdf.TextoSuave));

        var direita = new Cell().SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT)
            .SetVerticalAlignment(VerticalAlignment.BOTTOM).SetPaddingBottom(6f)
            .Add(Texto(pCabecalho.GeradoEm.ToString("dd/MM/yyyy", FormatacaoValor.PtBR), pNormal, EstiloPdf.FonteSubtitulo, EstiloPdf.Texto))
            .Add(Texto(pCabecalho.GeradoEm.ToString("HH:mm:ss", FormatacaoValor.PtBR), pNormal, EstiloPdf.FonteSubtitulo, EstiloPdf.Texto));

        return tabela.AddCell(esquerda).AddCell(direita);
    }

    internal static Paragraph Texto(string pTexto, PdfFont pFonte, float pTamanho, Color pCor)
        => new Paragraph(pTexto).SetFont(pFonte).SetFontSize(pTamanho).SetFontColor(pCor).SetMargin(0).SetMultipliedLeading(1.15f);

    /// <summary>A tabela de dados: monta título, grupos, linhas, subtotais e total geral.</summary>
    private sealed class Tabela<TLinha>(DefinicaoRelatorio<TLinha> pDefinicao, float pLargura, PdfFont pNormal, PdfFont pNegrito)
    {
        private readonly List<ColunaRelatorio<TLinha>> _Colunas = pDefinicao.Colunas.Where(c => c.NoPdf).ToList();
        private float[] _Larguras = [];

        internal Table Montar(IReadOnlyList<TLinha> pLinhas)
        {
            var pesos = _Colunas.Sum(c => c.Largura);
            _Larguras = _Colunas.Select(c => pLargura * c.Largura / pesos).ToArray();
            var tabela = new Table(_Larguras).SetWidth(pLargura);

            // Célula de CABEÇALHO: o iText a repete sozinho no topo de cada página nova.
            foreach (var coluna in _Colunas)
                tabela.AddHeaderCell(Celula(coluna.Titulo, pNegrito, EstiloPdf.CabecalhoColuna, EstiloPdf.Primaria, coluna.AlinhamentoEfetivo));

            if (pLinhas.Count == 0)
            {
                tabela.AddCell(Celula("Nenhum registro encontrado para os filtros informados.", pNormal, EstiloPdf.Branco,
                                      EstiloPdf.TextoSuave, AlinhamentoColuna.Centro, _Colunas.Count).SetPadding(10f));
                return tabela;
            }

            var geral = new decimal[_Colunas.Count];
            var linhaVisual = 0;

            foreach (var grupo in Agrupar(pLinhas))
            {
                var subtotal = new decimal[_Colunas.Count];

                if (pDefinicao.Quebra is { } quebra)
                    tabela.AddCell(Celula($"{quebra.Titulo}: {Rotulo(grupo.Chave)}", pNegrito, EstiloPdf.TituloGrupo,
                                          EstiloPdf.Primaria, AlinhamentoColuna.Esquerda, _Colunas.Count));

                foreach (var linha in grupo.Linhas)
                {
                    var fundo = linhaVisual++ % 2 == 1 ? EstiloPdf.LinhaAlternada : EstiloPdf.Branco;
                    for (var i = 0; i < _Colunas.Count; i++)
                    {
                        var coluna = _Colunas[i];
                        var valor = coluna.Valor(linha);
                        tabela.AddCell(Celula(Ajustar(FormatacaoValor.ParaPdf(valor, coluna.Tipo), coluna, i), pNormal, fundo,
                                              EstiloPdf.Texto, coluna.AlinhamentoEfetivo));
                        if (coluna.Totalizar)
                        {
                            var numero = FormatacaoValor.ParaDecimal(valor);
                            subtotal[i] += numero;
                            geral[i] += numero;
                        }
                    }
                }

                if (pDefinicao.Quebra is not null)
                    LinhaDeTotal(tabela, $"Subtotal {Rotulo(grupo.Chave)} — {Registros(grupo.Linhas.Count)}", subtotal,
                                 EstiloPdf.Subtotal, EstiloPdf.Primaria);
            }

            if (pDefinicao.TotalGeral)
                LinhaDeTotal(tabela, $"Total geral — {Registros(pLinhas.Count)}", geral, EstiloPdf.TotalGeral, EstiloPdf.Branco);

            return tabela;
        }

        /// <summary>
        /// Agrupa pela chave da quebra mantendo a ORDEM em que cada grupo aparece pela primeira vez. Assim a
        /// quebra sai certa mesmo com dados fora de ordem — no engine do CrediSIS, a quebra comparava só a linha
        /// anterior, e dados desordenados repetiam o mesmo grupo várias vezes.
        /// </summary>
        private IEnumerable<(object? Chave, List<TLinha> Linhas)> Agrupar(IReadOnlyList<TLinha> pLinhas)
            => pDefinicao.Quebra is { } quebra
                ? pLinhas.GroupBy(quebra.Chave).Select(g => (g.Key, g.ToList()))
                : [(null, pLinhas.ToList())];

        /// <summary>O rótulo ocupa as colunas ANTES da primeira totalizável; os totais vão embaixo das deles.</summary>
        private void LinhaDeTotal(Table pTabela, string pRotulo, decimal[] pTotais, Color pFundo, Color pCor)
        {
            var primeira = _Colunas.FindIndex(c => c.Totalizar);
            var span = primeira < 0 ? _Colunas.Count : primeira;

            pTabela.AddCell(Celula(pRotulo, pNegrito, pFundo, pCor, AlinhamentoColuna.Esquerda, span));
            for (var i = span; i < _Colunas.Count; i++)
            {
                var coluna = _Colunas[i];
                var texto = coluna.Totalizar ? FormatacaoValor.ParaPdf(pTotais[i], coluna.Tipo) : string.Empty;
                pTabela.AddCell(Celula(texto, pNegrito, pFundo, pCor, coluna.AlinhamentoEfetivo));
            }
        }

        /// <summary>Texto que não cabe na coluna é cortado com "..." para não quebrar a linha da tabela.</summary>
        private string Ajustar(string pTexto, ColunaRelatorio<TLinha> pColuna, int pIndice)
        {
            if (pColuna.Tipo != TipoColuna.Texto || pTexto.Length == 0)
                return pTexto;

            var maximo = _Larguras[pIndice] - 2 * PaddingHorizontal;
            if (pNormal.GetWidth(pTexto, EstiloPdf.FonteTabela) <= maximo)
                return pTexto;

            const string reticencias = "...";
            var limite = maximo - pNormal.GetWidth(reticencias, EstiloPdf.FonteTabela);
            var corte = pTexto.Length;
            while (corte > 0 && pNormal.GetWidth(pTexto[..corte], EstiloPdf.FonteTabela) > limite)
                corte--;
            return pTexto[..corte].TrimEnd() + reticencias;
        }

        private static string Rotulo(object? pChave) => pChave?.ToString() is { Length: > 0 } texto ? texto : "(sem valor)";

        private static string Registros(int pQuantidade) => pQuantidade == 1 ? "1 registro" : $"{pQuantidade} registros";

        private const float PaddingHorizontal = 4f;

        private static Cell Celula(string pTexto, PdfFont pFonte, Color pFundo, Color pCor, AlinhamentoColuna pAlinhamento, int pColunas = 1)
            => new Cell(1, pColunas)
                .SetBackgroundColor(pFundo)
                .SetBorder(Border.NO_BORDER)
                .SetBorderBottom(new SolidBorder(EstiloPdf.Borda, 0.5f))
                .SetPaddingTop(3f).SetPaddingBottom(3f)
                .SetPaddingLeft(PaddingHorizontal).SetPaddingRight(PaddingHorizontal)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                .SetTextAlignment(pAlinhamento switch
                {
                    AlinhamentoColuna.Centro => TextAlignment.CENTER,
                    AlinhamentoColuna.Direita => TextAlignment.RIGHT,
                    _ => TextAlignment.LEFT,
                })
                .Add(Texto(pTexto, pFonte, EstiloPdf.FonteTabela, pCor));
    }
}
