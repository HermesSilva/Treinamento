namespace Modulo.Common.Excecoes;

/// <summary>
/// Recusa de regra de negócio. Vira HTTP 422 com a mensagem ao usuário e, quando houver, os erros
/// por campo (<see cref="Campos"/>) — TODOS de uma vez, nunca um por gravação.
/// </summary>
/// <remarks>
/// A mensagem diz O QUE aconteceu e POR QUÊ. Frase genérica ("ocorreu um erro") é defeito.
/// </remarks>
public sealed class NegocioExcecao(string pMensagem, IReadOnlyDictionary<string, string[]>? pCampos = null)
    : Exception(pMensagem)
{
    /// <summary>Erros por nome de campo; vazio quando a recusa não é de um campo específico.</summary>
    public IReadOnlyDictionary<string, string[]> Campos { get; } = pCampos ?? new Dictionary<string, string[]>();
}
