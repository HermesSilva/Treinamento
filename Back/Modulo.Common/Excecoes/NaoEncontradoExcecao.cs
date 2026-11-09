namespace Modulo.Common.Excecoes;

/// <summary>O registro pedido não existe. Vira HTTP 404 com a mensagem ao usuário.</summary>
public sealed class NaoEncontradoExcecao(string pMensagem) : Exception(pMensagem);
