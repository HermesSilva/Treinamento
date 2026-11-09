using Modulo.Common.Lookups;

namespace Modulo.Common.Contratos;

/// <summary>Exemplo como trafega entre front, API e serviço. Nunca a entidade do EF.</summary>
public sealed record ExemploDTO(Guid ID, string Nome, decimal Preco, MODxSituacao Situacao, string SituacaoDescricao);
