using Microsoft.AspNetCore.Mvc;

using Launcher.Menu;

namespace Launcher.Controllers;

/// <summary>Entrega o menu da aplicação ao front (lista estática em <see cref="MenuEstatico"/>).</summary>
[ApiController]
[Route("api/menu")]
public sealed class MenuController : ControllerBase
{
    [HttpGet]
    [ResponseCache(Duration = 300)]
    public IReadOnlyList<MenuGrupo> Obter() => MenuEstatico.Grupos;
}
