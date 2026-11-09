namespace Treinamento.Core.Relatorios.Definicao;

/// <summary>
/// O que muda a cada emissão: os filtros usados e o momento. Vai no cabeçalho do PDF, para quem lê o papel
/// saber exatamente o que está vendo.
/// </summary>
/// <param name="Filtros">Os filtros aplicados, em texto ("Situação: Ativo · Nome contém: cane"). Vazio = sem filtro.</param>
/// <param name="GeradoEm">Momento da emissão (horário local).</param>
public sealed record CabecalhoRelatorio(string Filtros, DateTime GeradoEm);
