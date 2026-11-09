using Modulo.Common.Contratos;

namespace Modulo.Common.Portas;

/// <summary>Acesso a dado do exemplo. Implementado na Infra (EF Core); o Service só conhece esta porta.</summary>
public interface IRepositorioExemplo
{
    Task<IReadOnlyList<ExemploDTO>> ListarAsync(CancellationToken pCancelamento);

    Task<ExemploDTO?> ObterAsync(Guid pID, CancellationToken pCancelamento);

    Task<bool> ExisteNomeAsync(string pNome, Guid? pIgnorarID, CancellationToken pCancelamento);

    Task<Guid> IncluirAsync(ExemploGravacaoDTO pDados, CancellationToken pCancelamento);

    /// <summary>Altera o exemplo; devolve <c>false</c> quando ele não existe.</summary>
    Task<bool> AlterarAsync(Guid pID, ExemploGravacaoDTO pDados, CancellationToken pCancelamento);

    /// <summary>Exclui o exemplo; devolve <c>false</c> quando ele não existe.</summary>
    Task<bool> ExcluirAsync(Guid pID, CancellationToken pCancelamento);

    /// <summary>
    /// As linhas do relatório de exemplos, já filtradas e em ordem de situação e nome. Sem paginação: o
    /// relatório leva tudo o que o filtro alcança.
    /// </summary>
    Task<IReadOnlyList<ExemploRelatorioLinha>> ListarParaRelatorioAsync(FiltroRelatorioExemplos pFiltro, CancellationToken pCancelamento);
}
