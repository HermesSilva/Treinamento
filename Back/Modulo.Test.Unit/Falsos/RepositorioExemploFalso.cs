using Modulo.Common.Contratos;
using Modulo.Common.Lookups;
using Modulo.Common.Portas;

namespace Modulo.Test.Unit.Falsos;

/// <summary>
/// <see cref="IRepositorioExemplo"/> em memória, para testar a REGRA do serviço sem banco. Escrito à
/// mão de propósito: um falso explícito diz o comportamento na leitura, sem biblioteca de mock.
/// </summary>
internal sealed class RepositorioExemploFalso : IRepositorioExemplo
{
    public List<ExemploDTO> Itens { get; } = [];

    /// <summary>Quantas gravações chegaram ao repositório — prova de que a validação barrou antes.</summary>
    public int Gravacoes { get; private set; }

    public Task<IReadOnlyList<ExemploDTO>> ListarAsync(CancellationToken pCancelamento)
        => Task.FromResult<IReadOnlyList<ExemploDTO>>(Itens.OrderBy(e => e.Nome).ToList());

    public Task<ExemploDTO?> ObterAsync(Guid pID, CancellationToken pCancelamento)
        => Task.FromResult(Itens.FirstOrDefault(e => e.ID == pID));

    public Task<bool> ExisteNomeAsync(string pNome, Guid? pIgnorarID, CancellationToken pCancelamento)
        => Task.FromResult(Itens.Any(e => string.Equals(e.Nome, pNome, StringComparison.OrdinalIgnoreCase) && e.ID != pIgnorarID));

    public Task<Guid> IncluirAsync(ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        var id = Guid.NewGuid();
        Itens.Add(Converter(id, pDados));
        Gravacoes++;
        return Task.FromResult(id);
    }

    public Task<bool> AlterarAsync(Guid pID, ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        var indice = Itens.FindIndex(e => e.ID == pID);
        if (indice < 0)
            return Task.FromResult(false);
        Itens[indice] = Converter(pID, pDados);
        Gravacoes++;
        return Task.FromResult(true);
    }

    public Task<bool> ExcluirAsync(Guid pID, CancellationToken pCancelamento)
        => Task.FromResult(Itens.RemoveAll(e => e.ID == pID) > 0);

    /// <summary>O filtro que o serviço repassou na última chamada do relatório.</summary>
    public FiltroRelatorioExemplos? UltimoFiltroRelatorio { get; private set; }

    public Task<IReadOnlyList<ExemploRelatorioLinha>> ListarParaRelatorioAsync(FiltroRelatorioExemplos pFiltro, CancellationToken pCancelamento)
    {
        UltimoFiltroRelatorio = pFiltro;
        var linhas = Itens
            .Where(e => pFiltro.Situacao is null || e.Situacao == pFiltro.Situacao)
            .Where(e => string.IsNullOrWhiteSpace(pFiltro.Nome) || e.Nome.Contains(pFiltro.Nome, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Situacao).ThenBy(e => e.Nome)
            .Select(e => new ExemploRelatorioLinha(e.SituacaoDescricao, e.Nome, e.Preco, new DateTime(2026, 11, 9, 13, 0, 0, DateTimeKind.Utc)))
            .ToList();
        return Task.FromResult<IReadOnlyList<ExemploRelatorioLinha>>(linhas);
    }

    public ExemploDTO Semear(string pNome, decimal pPreco = 10m, MODxSituacao pSituacao = MODxSituacao.Ativo)
    {
        var item = Converter(Guid.NewGuid(), new ExemploGravacaoDTO(pNome, pPreco, pSituacao));
        Itens.Add(item);
        return item;
    }

    private static ExemploDTO Converter(Guid pID, ExemploGravacaoDTO pDados)
        => new(pID, pDados.Nome, pDados.Preco, pDados.Situacao, MODxLookupSuporte.Descricao(pDados.Situacao));
}
