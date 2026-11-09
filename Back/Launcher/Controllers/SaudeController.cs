using System.Reflection;

using Microsoft.AspNetCore.Mvc;

namespace Launcher.Controllers;

/// <summary>Sinal de vida do host e a versão que está no ar.</summary>
[ApiController]
[Route("api/saude")]
public sealed class SaudeController : ControllerBase
{
    [HttpGet]
    public IActionResult Obter() => Ok(new
    {
        Situacao = "ok",
        Versao = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
        Instante = DateTime.UtcNow,
    });
}
