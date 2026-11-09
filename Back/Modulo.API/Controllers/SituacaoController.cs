using Microsoft.AspNetCore.Mvc;

using Modulo.Common.Lookups;

namespace Modulo.API.Controllers;

/// <summary>
/// Opções da lookup <see cref="MODxSituacao"/>. Saem do ENUM gerado do MER — a mesma fonte do seed da
/// tabela —, então o front nunca crava código nem rótulo.
/// </summary>
[ApiController]
[Route("api/modulo/situacoes")]
public sealed class SituacaoController : ControllerBase
{
    public sealed record Opcao(short ID, string Descricao);

    [HttpGet]
    [ResponseCache(Duration = 300)]
    public IReadOnlyList<Opcao> Listar()
        => Enum.GetValues<MODxSituacao>()
               .Select(s => new Opcao((short)s, MODxLookupSuporte.Descricao(s)))
               .ToList();
}
