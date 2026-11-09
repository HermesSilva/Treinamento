using Modulo.Common.Lookups;

namespace Modulo.Common.Contratos;

/// <summary>O que o front envia para incluir ou alterar um exemplo.</summary>
public sealed record ExemploGravacaoDTO(string Nome, decimal Preco, MODxSituacao Situacao);
