using Microsoft.EntityFrameworkCore;

using Modulo.Common.Contratos;
using Modulo.Common.Lookups;
using Modulo.Common.Portas;
using Modulo.Infra.Persistencia.Entidades;

namespace Modulo.Infra.Persistencia.Repositorios;

/// <summary><see cref="IRepositorioExemplo"/> em EF Core. Leitura sem rastreamento, projetada direto no DTO.</summary>
internal sealed class RepositorioExemplo(MODxDBContext pContexto) : IRepositorioExemplo
{
    public async Task<IReadOnlyList<ExemploDTO>> ListarAsync(CancellationToken pCancelamento)
        => await Projetar(pContexto.MODxExemplo.OrderBy(e => e.Nome)).ToListAsync(pCancelamento);

    public Task<ExemploDTO?> ObterAsync(Guid pID, CancellationToken pCancelamento)
        => Projetar(pContexto.MODxExemplo.Where(e => e.MODxExemploID == pID)).FirstOrDefaultAsync(pCancelamento);

    public Task<bool> ExisteNomeAsync(string pNome, Guid? pIgnorarID, CancellationToken pCancelamento)
        => pContexto.MODxExemplo.AnyAsync(e => e.Nome == pNome && e.MODxExemploID != pIgnorarID, pCancelamento);

    public async Task<Guid> IncluirAsync(ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        var entidade = new MODxExemplo { MODxExemploID = Guid.NewGuid() };
        Copiar(pDados, entidade);
        pContexto.MODxExemplo.Add(entidade);
        await pContexto.SaveChangesAsync(pCancelamento);
        return entidade.MODxExemploID;
    }

    public async Task<bool> AlterarAsync(Guid pID, ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        var entidade = await pContexto.MODxExemplo.FirstOrDefaultAsync(e => e.MODxExemploID == pID, pCancelamento);
        if (entidade is null)
            return false;

        Copiar(pDados, entidade);
        await pContexto.SaveChangesAsync(pCancelamento);
        return true;
    }

    public async Task<bool> ExcluirAsync(Guid pID, CancellationToken pCancelamento)
        => await pContexto.MODxExemplo.Where(e => e.MODxExemploID == pID).ExecuteDeleteAsync(pCancelamento) > 0;

    public async Task<IReadOnlyList<ExemploRelatorioLinha>> ListarParaRelatorioAsync(FiltroRelatorioExemplos pFiltro, CancellationToken pCancelamento)
    {
        var consulta = pContexto.MODxExemplo.AsNoTracking();
        if (pFiltro.Situacao is { } situacao)
            consulta = consulta.Where(e => e.MODxSituacaoID == situacao);
        if (!string.IsNullOrWhiteSpace(pFiltro.Nome))
            consulta = consulta.Where(e => e.Nome.Contains(pFiltro.Nome.Trim()));

        var linhas = await (from e in consulta
                            join s in pContexto.MODxSituacao on e.MODxSituacaoID equals s.MODxSituacaoID
                            orderby e.MODxSituacaoID, e.Nome
                            select new { s.Valor, e.Nome, e.Preco, e.DataCriacao })
                           .ToListAsync(pCancelamento);

        // A data é gravada em UTC (SaveChanges usa DateTime.UtcNow), mas volta do banco sem "fuso". Marcar
        // como UTC aqui é o que permite ao relatório mostrá-la no horário local.
        return linhas.Select(l => new ExemploRelatorioLinha(l.Valor, l.Nome, l.Preco, DateTime.SpecifyKind(l.DataCriacao, DateTimeKind.Utc)))
                     .ToList();
    }

    private static void Copiar(ExemploGravacaoDTO pDados, MODxExemplo pEntidade)
    {
        pEntidade.Nome = pDados.Nome;
        pEntidade.Preco = pDados.Preco;
        pEntidade.MODxSituacaoID = pDados.Situacao;
    }

    /// <summary>
    /// Projeção no DTO — SEMPRE o último passo. Filtro e ordenação vão na ENTIDADE, antes daqui: depois
    /// de virar <c>record</c> com construtor, o EF não traduz mais <c>Where</c>/<c>OrderBy</c> para SQL.
    /// </summary>
    private IQueryable<ExemploDTO> Projetar(IQueryable<MODxExemplo> pOrigem)
        => from e in pOrigem.AsNoTracking()
           join s in pContexto.MODxSituacao on e.MODxSituacaoID equals s.MODxSituacaoID
           select new ExemploDTO(e.MODxExemploID, e.Nome, e.Preco, e.MODxSituacaoID, s.Valor);
}
