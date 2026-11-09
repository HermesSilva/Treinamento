namespace Modulo.Infra.Persistencia.Rotinas;

/// <summary>
/// Um exemplo com o preço original e o preço com desconto CALCULADO NO BANCO pela function
/// <c>MODxFN_PrecoComDesconto</c>, dentro da própria consulta LINQ.
/// </summary>
public sealed record ExemploComDescontoLinha(Guid ID, string Nome, decimal Preco, decimal PrecoComDesconto);
