using System.Text;

using Microsoft.Extensions.Time.Testing;

using Modulo.Common.Contratos;
using Modulo.Common.Excecoes;
using Modulo.Common.Lookups;
using Modulo.Service.Relatorios;
using Modulo.Test.Unit.Falsos;

namespace Modulo.Test.Unit.Service;

public sealed class ServicoRelatorioExemplosTestes
{
    private readonly RepositorioExemploFalso _Repositorio = new();
    private readonly ServicoRelatorioExemplos _Servico;
    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    public ServicoRelatorioExemplosTestes()
    {
        var relogio = new FakeTimeProvider(new DateTimeOffset(2026, 11, 9, 14, 30, 0, TimeSpan.Zero));
        relogio.SetLocalTimeZone(TimeZoneInfo.Utc);
        _Servico = new ServicoRelatorioExemplos(_Repositorio, relogio);
        _Repositorio.Semear("Caneta", 3.5m);
        _Repositorio.Semear("Lápis", 1m, MODxSituacao.Inativo);
    }

    [Fact]
    public async Task Csv_LinearComSituacaoEmCadaLinha()
    {
        var arquivo = await _Servico.GerarCsvAsync(new FiltroRelatorioExemplos(null, null), Cancelamento);
        var linhas = Encoding.UTF8.GetString(arquivo.Conteudo, 3, arquivo.Conteudo.Length - 3).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("relatorio-exemplos-por-situacao-20261109-143000.csv", arquivo.NomeArquivo);
        Assert.Equal("Situação;Nome;Criado em;Preço", linhas[0]);
        Assert.StartsWith("Ativo;Caneta;", linhas[1]);
        Assert.EndsWith(";3,50", linhas[1]);
        Assert.StartsWith("Inativo;Lápis;", linhas[2]);
    }

    [Fact]
    public async Task Pdf_DevolveArquivoPdf()
    {
        var arquivo = await _Servico.GerarPdfAsync(new FiltroRelatorioExemplos(MODxSituacao.Ativo, null), Cancelamento);

        Assert.Equal("application/pdf", arquivo.TipoConteudo);
        Assert.Equal("relatorio-exemplos-por-situacao-20261109-143000.pdf", arquivo.NomeArquivo);
    }

    [Fact]
    public async Task Filtro_NomeRepassadoSemEspacosNasPontas()
    {
        await _Servico.GerarCsvAsync(new FiltroRelatorioExemplos(MODxSituacao.Ativo, "  cane  "), Cancelamento);

        Assert.Equal(new FiltroRelatorioExemplos(MODxSituacao.Ativo, "cane"), _Repositorio.UltimoFiltroRelatorio);
    }

    [Fact]
    public async Task FiltrosInvalidos_TodosOsErrosDeUmaVez_SemConsultar()
    {
        var erro = await Assert.ThrowsAsync<NegocioExcecao>(() =>
            _Servico.GerarPdfAsync(new FiltroRelatorioExemplos((MODxSituacao)99, new string('x', 121)), Cancelamento));

        Assert.Equal(["Nome", "Situacao"], erro.Campos.Keys.Order());
        Assert.Null(_Repositorio.UltimoFiltroRelatorio);
    }

    [Theory]
    [InlineData(null, null, "")]
    [InlineData(MODxSituacao.Ativo, null, "Situação: Ativo")]
    [InlineData(MODxSituacao.Inativo, " cane ", "Situação: Inativo · Nome contém \"cane\"")]
    public void DescreverFiltro_TextoParaOCabecalho(MODxSituacao? pSituacao, string? pNome, string pEsperado)
        => Assert.Equal(pEsperado, ServicoRelatorioExemplos.DescreverFiltro(new FiltroRelatorioExemplos(pSituacao, pNome)));

    [Fact]
    public void Definicao_EValida()
        => new RelatorioExemplosDefinicao().Validar();
}
