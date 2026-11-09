using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

using Modulo.Common.Excecoes;

namespace Modulo.API.Configuracao;

/// <summary>
/// Traduz as exceções de negócio em respostas HTTP com <c>ProblemDetails</c> — o formato que o front
/// (Front/App/src/core/api/cliente.ts) lê:
/// <list type="bullet">
/// <item><see cref="NegocioExcecao"/> → 422, com a mensagem e TODOS os erros por campo;</item>
/// <item><see cref="NaoEncontradoExcecao"/> → 404, com a mensagem.</item>
/// </list>
/// </summary>
public sealed class FiltroNegocioExcecao : IExceptionFilter
{
    public void OnException(ExceptionContext pContexto)
    {
        switch (pContexto.Exception)
        {
            case NegocioExcecao negocio:
                pContexto.Result = new UnprocessableEntityObjectResult(
                    new ValidationProblemDetails(negocio.Campos.ToDictionary(c => c.Key, c => c.Value))
                    {
                        Status = StatusCodes.Status422UnprocessableEntity,
                        Title = negocio.Message,
                    });
                break;

            case NaoEncontradoExcecao naoEncontrado:
                pContexto.Result = new NotFoundObjectResult(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = naoEncontrado.Message,
                });
                break;

            default:
                return;
        }
        pContexto.ExceptionHandled = true;
    }
}
