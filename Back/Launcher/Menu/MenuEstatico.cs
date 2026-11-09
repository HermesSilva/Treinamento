namespace Launcher.Menu;

/// <summary>
/// O MENU DA APLICAÇÃO — lista estática, FONTE ÚNICA. O front não tem menu próprio: busca este em
/// <c>GET /api/menu</c> e só o renderiza (sanfona). Tela nova entra aqui, com a rota que o front já
/// registra; rota sem tela no front aparece no menu e cai na página "não encontrada".
/// </summary>
public static class MenuEstatico
{
    public static IReadOnlyList<MenuGrupo> Grupos { get; } =
    [
        new("inicio", "Início", "house",
        [
            new("painel", "Painel", "/", "layout-dashboard"),
        ]),
        new("modulo", "Módulo", "boxes",
        [
            new("modulo-exemplos", "Exemplos", "/modulo/exemplos", "list"),
            new("modulo-exemplo-novo", "Novo exemplo", "/modulo/exemplos/novo", "plus"),
        ]),
        new("relatorios", "Relatórios", "file-text",
        [
            new("relatorio-exemplos", "Exemplos por situação", "/relatorios/exemplos", "file-down"),
        ]),
        new("sistema", "Sistema", "settings",
        [
            new("sistema-sobre", "Sobre", "/sobre", "info"),
        ]),
    ];
}
