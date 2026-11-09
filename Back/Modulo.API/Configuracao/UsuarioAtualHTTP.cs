using System.Security.Claims;

using Microsoft.AspNetCore.Http;

using Modulo.Common.Portas;

namespace Modulo.API.Configuracao;

/// <summary>
/// <see cref="IUsuarioAtual"/> lido do usuário autenticado do pedido HTTP (claim
/// <see cref="ClaimTypes.NameIdentifier"/> ou <c>sub</c>). Sem autenticação, devolve
/// <see cref="Guid.Empty"/>.
/// </summary>
internal sealed class UsuarioAtualHTTP(IHttpContextAccessor pAcessor) : IUsuarioAtual
{
    public Guid UsuarioID
    {
        get
        {
            var usuario = pAcessor.HttpContext?.User;
            var valor = usuario?.FindFirstValue(ClaimTypes.NameIdentifier) ?? usuario?.FindFirstValue("sub");
            return Guid.TryParse(valor, out var id) ? id : Guid.Empty;
        }
    }
}
