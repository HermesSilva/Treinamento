namespace Treinamento.Core.Relatorios.Definicao;

/// <summary>
/// Quebra do PDF: as linhas são agrupadas pelo valor de <see cref="Chave"/>; cada grupo ganha uma linha de
/// título antes ("Situação: Ativo") e uma de SUBTOTAL depois, com a contagem e a soma das colunas
/// totalizáveis. O CSV não tem quebra: ele é linear.
/// </summary>
/// <typeparam name="TLinha">O tipo de cada linha de dados.</typeparam>
public sealed class QuebraRelatorio<TLinha>
{
    /// <summary>Nome do que agrupa, usado nos rótulos ("Situação").</summary>
    public required string Titulo { get; init; }

    /// <summary>O valor que define o grupo de cada linha.</summary>
    public required Func<TLinha, object?> Chave { get; init; }
}
