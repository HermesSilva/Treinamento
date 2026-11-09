using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Modulo.Common.Contratos;
using Modulo.Common.Lookups;
using Modulo.Service.Relatorios;

using Treinamento.Core.Relatorios;

namespace Modulo.API.Controllers;

/// <summary>
/// Relatório "Exemplos por situação" em PDF (com quebra e totais) ou CSV (linear, para Excel). GET com os
/// filtros na URL: é uma leitura, pode ser repetida e o endereço descreve exatamente o arquivo.
/// </summary>
[ApiController]
[Route("api/modulo/relatorios/exemplos")]
public sealed class RelatorioExemplosController(ServicoRelatorioExemplos pServico) : ControllerBase
{
    /// <summary>PDF com quebra por situação, subtotal por grupo e total geral.</summary>
    /// <param name="situacao">Código da situação (1 = Ativo, 2 = Inativo). Vazio = todas.</param>
    /// <param name="nome">Trecho do nome. Vazio = todos.</param>
    /// <param name="pCancelamento">Cancelamento do pedido.</param>
    [HttpGet("pdf")]
    [Produces(ArquivoRelatorio.TipoPdf)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pdf([FromQuery] short? situacao, [FromQuery] string? nome, CancellationToken pCancelamento)
        => Arquivo(await pServico.GerarPdfAsync(Filtro(situacao, nome), pCancelamento));

    /// <summary>CSV linear (uma linha por exemplo, separador ";", UTF-8 com BOM) para abrir no Excel.</summary>
    /// <param name="situacao">Código da situação (1 = Ativo, 2 = Inativo). Vazio = todas.</param>
    /// <param name="nome">Trecho do nome. Vazio = todos.</param>
    /// <param name="pCancelamento">Cancelamento do pedido.</param>
    [HttpGet("csv")]
    [Produces(ArquivoRelatorio.TipoCsv)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Csv([FromQuery] short? situacao, [FromQuery] string? nome, CancellationToken pCancelamento)
        => Arquivo(await pServico.GerarCsvAsync(Filtro(situacao, nome), pCancelamento));

    /// <summary>
    /// A situação chega como NÚMERO e só aqui vira o enum. Se o parâmetro fosse o enum, o ASP.NET recusaria um
    /// código inexistente (99) antes do serviço, com 400 e mensagem genérica; assim quem recusa é o serviço,
    /// com 422 e a mensagem em português no campo — o mesmo padrão do CRUD.
    /// </summary>
    private static FiltroRelatorioExemplos Filtro(short? pSituacao, string? pNome) => new((MODxSituacao?)pSituacao, pNome);

    /// <summary>
    /// Devolve o arquivo com <c>Content-Disposition: attachment; filename=…</c> — é daí que o navegador (e o front)
    /// tira o nome do arquivo baixado.
    /// </summary>
    private FileContentResult Arquivo(ArquivoRelatorio pArquivo) => File(pArquivo.Conteudo, pArquivo.TipoConteudo, pArquivo.NomeArquivo);
}
