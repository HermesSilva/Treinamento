using Modulo.Common.Lookups;

namespace Modulo.Common.Contratos;

/// <summary>Filtros do relatório de exemplos. Tudo opcional: sem filtro, saem todos.</summary>
/// <param name="Situacao">Só os exemplos nesta situação.</param>
/// <param name="Nome">Só os exemplos cujo nome CONTÉM este trecho.</param>
public sealed record FiltroRelatorioExemplos(MODxSituacao? Situacao, string? Nome);
