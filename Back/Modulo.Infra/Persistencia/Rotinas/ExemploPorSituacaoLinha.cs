namespace Modulo.Infra.Persistencia.Rotinas;

/// <summary>
/// Uma linha devolvida pela procedure <c>MODxSP_ListarExemplosPorSituacao</c>. Não é tabela: é o FORMATO do
/// resultado. O EF casa cada coluna do SELECT da procedure com a propriedade de mesmo nome.
/// </summary>
public sealed class ExemploPorSituacaoLinha
{
    public Guid ID { get; init; }
    public string Nome { get; init; } = string.Empty;
    public decimal Preco { get; init; }
    public string Situacao { get; init; } = string.Empty;
}
