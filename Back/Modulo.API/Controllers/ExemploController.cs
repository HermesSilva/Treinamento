using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Modulo.Common.Contratos;
using Modulo.Service.Servicos;

namespace Modulo.API.Controllers;

/// <summary>CRUD de exemplo. O controller só traduz HTTP; a regra está no <see cref="ServicoExemplo"/>.</summary>
[ApiController]
[Route("api/modulo/exemplos")]
public sealed class ExemploController(ServicoExemplo pServico) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ExemploDTO>> Listar(CancellationToken pCancelamento)
        => pServico.ListarAsync(pCancelamento);

    [HttpGet("{pID:guid}")]
    public Task<ExemploDTO> Obter(Guid pID, CancellationToken pCancelamento)
        => pServico.ObterAsync(pID, pCancelamento);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Incluir(ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        var id = await pServico.IncluirAsync(pDados, pCancelamento);
        return CreatedAtAction(nameof(Obter), new { pID = id }, new { ID = id });
    }

    [HttpPut("{pID:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Alterar(Guid pID, ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        await pServico.AlterarAsync(pID, pDados, pCancelamento);
        return NoContent();
    }

    [HttpDelete("{pID:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid pID, CancellationToken pCancelamento)
    {
        await pServico.ExcluirAsync(pID, pCancelamento);
        return NoContent();
    }
}
