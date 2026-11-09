namespace Launcher.Menu;

/// <summary>Uma seção do menu sanfona: o cabeçalho que abre e fecha, e os itens dentro dele.</summary>
/// <param name="ID">Identificador estável; o front o usa para lembrar quais seções estavam abertas.</param>
/// <param name="Titulo">Texto do cabeçalho.</param>
/// <param name="Icone">Nome do ícone do catálogo do front (lucide); vazio = sem ícone.</param>
/// <param name="Itens">Entradas da seção, na ordem de exibição.</param>
public sealed record MenuGrupo(string ID, string Titulo, string Icone, IReadOnlyList<MenuItem> Itens);
