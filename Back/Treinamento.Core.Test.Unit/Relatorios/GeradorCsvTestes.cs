using System.Text;

using Treinamento.Core.Relatorios;

using Treinamento.Core.Relatorios.Csv;
using Treinamento.Core.Relatorios.Definicao;
using Treinamento.Core.Test.Unit.Relatorios.Apoio;

namespace Treinamento.Core.Test.Unit.Relatorios;

public sealed class GeradorCsvTestes
{
    private static readonly DateTime _Agora = new(2026, 11, 9, 14, 30, 0);
    private static readonly DateTime _Quando = new(2026, 11, 9, 10, 5, 7);

    private static string[] Linhas(ArquivoRelatorio pArquivo)
        => Encoding.UTF8.GetString(pArquivo.Conteudo, 3, pArquivo.Conteudo.Length - 3)
                   .Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void Gerar_Utf8ComBomNomeETipo()
    {
        var arquivo = GeradorCsv.Gerar(new RelatorioTeste(), [], _Agora);

        Assert.Equal("text/csv", arquivo.TipoConteudo);
        Assert.Equal("relatorio-teste-20261109-143000.csv", arquivo.NomeArquivo);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, arquivo.Conteudo[..3]);
    }

    [Fact]
    public void Linear_TitulosEUmaLinhaPorRegistro_SemSubtotalNemTotal()
    {
        LinhaTeste[] dados =
        [
            new("Ativo", "Caneta", 3.5m, 2, _Quando),
            new("Ativo", "Borracha", 1.99m, 1, _Quando),
            new("Inativo", "Lápis", 1234.5m, 10, _Quando),
        ];

        var linhas = Linhas(GeradorCsv.Gerar(new RelatorioTeste(), dados, _Agora));

        Assert.Equal(
        [
            "Grupo;Nome;Quando;Qtd;Valor",
            "Ativo;Caneta;09/11/2026 10:05:07;2;3,50",
            "Ativo;Borracha;09/11/2026 10:05:07;1;1,99",
            "Inativo;Lápis;09/11/2026 10:05:07;10;1234,50",
        ], linhas);
    }

    [Fact]
    public void ColunaDaQuebra_PresenteNoCsvMesmoForaDoPdf()
        => Assert.StartsWith("Grupo;", Linhas(GeradorCsv.Gerar(new RelatorioTeste(pComQuebra: true), [], _Agora))[0]);

    [Fact]
    public void Numeros_SemSeparadorDeMilharESemSimboloDeMoeda_ParaOExcelSomar()
    {
        var linha = Linhas(GeradorCsv.Gerar(new RelatorioTeste(), [new("A", "X", 1234567.891m, 12345, _Quando)], _Agora))[1];

        Assert.EndsWith(";12345;1234567,89", linha);
        Assert.DoesNotContain("R$", linha);
    }

    [Theory]
    [InlineData("Caneta; azul", "\"Caneta; azul\"")]
    [InlineData("Caneta \"premium\"", "\"Caneta \"\"premium\"\"\"")]
    [InlineData("duas\nlinhas", "\"duas\nlinhas\"")]
    public void Texto_ComSeparadorAspasOuQuebra_VaiEntreAspas(string pNome, string pEsperado)
    {
        var arquivo = GeradorCsv.Gerar(new RelatorioTeste(), [new("A", pNome, 1m, 1, _Quando)], _Agora);
        var texto = Encoding.UTF8.GetString(arquivo.Conteudo, 3, arquivo.Conteudo.Length - 3);

        Assert.Contains($";{pEsperado};", texto);
    }

    [Theory]
    [InlineData("=SOMA(A1:A9)")]
    [InlineData("+5")]
    [InlineData("-5")]
    [InlineData("@SUM(1)")]
    public void Texto_QueSeriaFormula_GanhaApostrofo(string pNome)
    {
        var linha = Linhas(GeradorCsv.Gerar(new RelatorioTeste(), [new("A", pNome, 1m, 1, _Quando)], _Agora))[1];

        Assert.StartsWith($"A;'{pNome};", linha);
    }

    [Fact]
    public void DataEmUtc_SaiNoHorarioLocal()
    {
        var utc = new DateTime(2026, 11, 9, 13, 0, 0, DateTimeKind.Utc);
        var esperado = utc.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");

        var linha = Linhas(GeradorCsv.Gerar(new RelatorioTeste(), [new("A", "X", 1m, 1, utc)], _Agora))[1];

        Assert.Contains($";{esperado};", linha);
    }
}
