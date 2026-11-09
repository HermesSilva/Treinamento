using Modulo.Common.Contratos;
using Modulo.Common.Excecoes;
using Modulo.Common.Lookups;
using Modulo.Common.Portas;

using Treinamento.Core.Relatorios;
using Treinamento.Core.Relatorios.Csv;
using Treinamento.Core.Relatorios.Definicao;
using Treinamento.Core.Relatorios.Pdf;

namespace Modulo.Service.Relatorios;

/// <summary>
/// Emite o relatório de exemplos em PDF ou CSV: valida o filtro, busca as linhas pela porta do repositório e
/// entrega ao motor. O serviço não sabe desenhar PDF nem montar CSV — só sabe O QUE pedir.
/// </summary>
/// <param name="pRepositorio">De onde vêm as linhas.</param>
/// <param name="pRelogio">O "agora" (injetado para o teste poder fixar a hora do arquivo).</param>
public sealed class ServicoRelatorioExemplos(IRepositorioExemplo pRepositorio, TimeProvider pRelogio)
{
    private static readonly RelatorioExemplosDefinicao _Definicao = new();

    public async Task<ArquivoRelatorio> GerarPdfAsync(FiltroRelatorioExemplos pFiltro, CancellationToken pCancelamento)
    {
        var (linhas, agora) = await BuscarAsync(pFiltro, pCancelamento);
        return GeradorPdf.Gerar(_Definicao, linhas, new CabecalhoRelatorio(DescreverFiltro(pFiltro), agora));
    }

    public async Task<ArquivoRelatorio> GerarCsvAsync(FiltroRelatorioExemplos pFiltro, CancellationToken pCancelamento)
    {
        var (linhas, agora) = await BuscarAsync(pFiltro, pCancelamento);
        return GeradorCsv.Gerar(_Definicao, linhas, agora);
    }

    private async Task<(IReadOnlyList<ExemploRelatorioLinha> Linhas, DateTime Agora)> BuscarAsync(FiltroRelatorioExemplos pFiltro, CancellationToken pCancelamento)
    {
        Validar(pFiltro);
        var linhas = await pRepositorio.ListarParaRelatorioAsync(pFiltro with { Nome = pFiltro.Nome?.Trim() }, pCancelamento);
        return (linhas, pRelogio.GetLocalNow().DateTime);
    }

    /// <summary>Todos os erros de uma vez, por campo — o mesmo padrão do CRUD.</summary>
    private static void Validar(FiltroRelatorioExemplos pFiltro)
    {
        var erros = new Dictionary<string, string[]>();

        if (pFiltro.Situacao is { } situacao && !Enum.IsDefined(situacao))
            erros[nameof(pFiltro.Situacao)] = [$"A situação {(short)situacao} não existe. Escolha Ativo, Inativo ou deixe em branco para todas."];

        if (pFiltro.Nome is { Length: > 120 } nome)
            erros[nameof(pFiltro.Nome)] = [$"O trecho do nome tem {nome.Length} caracteres; o limite é 120."];

        if (erros.Count > 0)
            throw new NegocioExcecao("O relatório não foi gerado: corrija os filtros marcados.", erros);
    }

    /// <summary>O filtro em texto, para o cabeçalho do PDF: quem lê o papel sabe o que está vendo.</summary>
    internal static string DescreverFiltro(FiltroRelatorioExemplos pFiltro)
    {
        var partes = new List<string>();
        if (pFiltro.Situacao is { } situacao)
            partes.Add($"Situação: {MODxLookupSuporte.Descricao(situacao)}");
        if (!string.IsNullOrWhiteSpace(pFiltro.Nome))
            partes.Add($"Nome contém \"{pFiltro.Nome.Trim()}\"");
        return string.Join(" · ", partes);
    }
}
