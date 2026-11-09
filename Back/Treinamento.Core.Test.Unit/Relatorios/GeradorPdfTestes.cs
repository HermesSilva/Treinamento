using System.Text.RegularExpressions;

using Treinamento.Core.Relatorios.Definicao;
using Treinamento.Core.Relatorios.Pdf;
using Treinamento.Core.Test.Unit.Relatorios.Apoio;

namespace Treinamento.Core.Test.Unit.Relatorios;

public sealed class GeradorPdfTestes
{
    private static readonly DateTime _Agora = new(2026, 11, 9, 14, 30, 0);
    private static readonly CabecalhoRelatorio _Cabecalho = new("Grupo: A", _Agora);

    private static readonly LinhaTeste[] _Linhas =
    [
        new("Ativo", "Caneta", 3.50m, 2, _Agora),
        new("Ativo", "Borracha", 1.99m, 1, _Agora),
        new("Inativo", "Lápis", 1.00m, 10, _Agora),
    ];

    [Fact]
    public void Gerar_DevolvePdfComNomeETipo()
    {
        var arquivo = GeradorPdf.Gerar(new RelatorioTeste(), _Linhas, _Cabecalho);

        Assert.Equal("application/pdf", arquivo.TipoConteudo);
        Assert.Equal("relatorio-teste-20261109-143000.pdf", arquivo.NomeArquivo);
        Assert.Equal("%PDF-", System.Text.Encoding.ASCII.GetString(arquivo.Conteudo, 0, 5));
    }

    [Fact]
    public void Cabecalho_TemSistemaTituloFiltrosEMomento()
    {
        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(), _Linhas, _Cabecalho).Conteudo);

        Assert.Contains("Treinamento", texto);
        Assert.Contains("Relatório de teste", texto);
        Assert.Contains("Filtros: Grupo: A", texto);
        Assert.Contains("09/11/2026", texto);
        Assert.Contains("14:30:00", texto);
    }

    [Fact]
    public void Quebra_TituloDeGrupoSubtotalPorGrupoETotalGeral()
    {
        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(), _Linhas, _Cabecalho).Conteudo);

        Assert.Contains("Grupo: Ativo", texto);
        Assert.Contains("Grupo: Inativo", texto);
        Assert.Matches(@"Subtotal Ativo — 2 registros\s+3\s+R\$ 5,49", texto);
        Assert.Matches(@"Subtotal Inativo — 1 registro\s+10\s+R\$ 1,00", texto);
        Assert.Matches(@"Total geral — 3 registros\s+13\s+R\$ 6,49", texto);
    }

    [Fact]
    public void Quebra_DadosForaDeOrdem_UmTituloPorGrupo()
    {
        LinhaTeste[] desordenadas = [_Linhas[0], _Linhas[2], _Linhas[1]];

        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(), desordenadas, _Cabecalho).Conteudo);

        Assert.Single(Regex.Matches(texto, "Grupo: Ativo"));
        Assert.Matches(@"Subtotal Ativo — 2 registros\s+3\s+R\$ 5,49", texto);
    }

    [Fact]
    public void ColunaDaQuebra_ForaDaTabelaDoPdf()
    {
        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(), _Linhas, _Cabecalho).Conteudo);

        Assert.Matches(@"Nome\s+Quando\s+Qtd\s+Valor", texto);
        Assert.DoesNotMatch(@"Grupo\s+Nome", texto);
    }

    [Fact]
    public void SemQuebra_SemSubtotalMasComTotalGeral()
    {
        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(pComQuebra: false), _Linhas, _Cabecalho).Conteudo);

        Assert.DoesNotContain("Subtotal", texto);
        Assert.Matches(@"Total geral — 3 registros\s+13\s+R\$ 6,49", texto);
    }

    [Fact]
    public void SemDados_ExplicaQueONadaVeioDoFiltro()
    {
        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(), [], _Cabecalho).Conteudo);

        Assert.Contains("Nenhum registro encontrado para os filtros informados.", texto);
        Assert.DoesNotContain("Total geral", texto);
    }

    [Fact]
    public void MuitasLinhas_VariasPaginasComTitulosRepetidosERodapePaginado()
    {
        var muitas = Enumerable.Range(1, 150).Select(i => new LinhaTeste(i <= 75 ? "A" : "B", $"Item {i:000}", i, 1, _Agora)).ToList();

        var paginas = LeitorPdf.Paginas(GeradorPdf.Gerar(new RelatorioTeste(), muitas, _Cabecalho).Conteudo);

        Assert.True(paginas.Count > 1, $"esperava mais de uma página, veio {paginas.Count}");
        for (var i = 0; i < paginas.Count; i++)
        {
            Assert.Matches(@"Nome\s+Quando\s+Qtd\s+Valor", paginas[i]);
            Assert.Contains($"Página {i + 1} de {paginas.Count}", paginas[i]);
            Assert.Contains("Gerado em 09/11/2026 14:30", paginas[i]);
        }
        Assert.Matches(@"Total geral — 150 registros\s+150\s+R\$ 11\.325,00", paginas[^1]);
    }

    [Fact]
    public void TextoLongo_CortadoComReticencias()
    {
        var longa = new LinhaTeste("A", new string('M', 300), 1m, 1, _Agora);

        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(), [longa], _Cabecalho).Conteudo);

        Assert.Contains("MMM...", texto);
        Assert.DoesNotContain(new string('M', 300), texto);
    }

    [Fact]
    public void Acentos_SaemCorretos()
    {
        var texto = LeitorPdf.Tudo(GeradorPdf.Gerar(new RelatorioTeste(), _Linhas, _Cabecalho).Conteudo);

        Assert.Contains("Lápis", texto);
        Assert.Contains("Relatório", texto);
    }

    [Fact]
    public void Paisagem_PaginaMaisLargaQueAlta()
    {
        var pdf = GeradorPdf.Gerar(new RelatorioTeste(pOrientacao: OrientacaoPagina.Paisagem), _Linhas, _Cabecalho).Conteudo;

        using var documento = new iText.Kernel.Pdf.PdfDocument(new iText.Kernel.Pdf.PdfReader(new MemoryStream(pdf)));
        var tamanho = documento.GetPage(1).GetPageSize();
        Assert.True(tamanho.GetWidth() > tamanho.GetHeight());
    }
}
