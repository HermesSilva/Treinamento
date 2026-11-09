namespace Launcher.Menu;

/// <summary>Uma entrada clicável do menu.</summary>
/// <param name="ID">Identificador estável (chave no front e no teste).</param>
/// <param name="Titulo">Texto exibido, em português, como o usuário lê.</param>
/// <param name="Rota">Rota do front aberta pelo item (ex.: <c>/modulo/exemplos</c>).</param>
/// <param name="Icone">Nome do ícone do catálogo do front (lucide); vazio = sem ícone.</param>
public sealed record MenuItem(string ID, string Titulo, string Rota, string Icone = "");
