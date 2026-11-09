#nullable enable

using Microsoft.EntityFrameworkCore;

using Modulo.Common.Lookups;
using Modulo.Infra.Persistencia.Rotinas;

namespace Modulo.Infra.Persistencia;

// ROTINAS DO BANCO (function e procedure) expostas como métodos comuns do DbContext.
//
// Quem chama não precisa saber que existe SQL do outro lado: chama `contexto.CalcularPrecoComDescontoAsync(...)`
// ou `contexto.ListarExemplosPorSituacaoAsync(...)` como qualquer método. Criar e alterar as rotinas é trabalho
// das MIGRAÇÕES (o SQL está em Persistencia/Rotinas/*.vN.sql); este arquivo só as CHAMA.
public sealed partial class MODxDBContext
{
    private const string FunctionPrecoComDesconto = "MODxFN_PrecoComDesconto";

    // ── Exemplo 1 — FUNCTION: recebe parâmetros e devolve um valor ───────────────────────────────

    /// <summary>
    /// Preço com desconto, calculado PELO BANCO (function <c>MODxFN_PrecoComDesconto</c>), para usar
    /// DENTRO de consultas LINQ: <c>.Select(e =&gt; MODxDBContext.PrecoComDesconto(e.Preco, 10))</c>. O EF
    /// traduz a chamada para SQL — o corpo deste método nunca roda.
    /// </summary>
    /// <exception cref="NotSupportedException">Se chamado fora de uma consulta LINQ ao banco.</exception>
    public static decimal PrecoComDesconto(decimal pPreco, decimal pPercentualDesconto)
        => throw new NotSupportedException(
            $"{nameof(PrecoComDesconto)} é a function {FunctionPrecoComDesconto} do banco e só funciona dentro de uma " +
            $"consulta LINQ do EF. Para um cálculo avulso, use {nameof(CalcularPrecoComDescontoAsync)}.");

    /// <summary>
    /// Chamada AVULSA da function: devolve o preço com desconto calculado pelo banco.
    /// Percentual fora de 0..100 faz o banco recusar, com a mensagem dele.
    /// </summary>
    public Task<decimal> CalcularPrecoComDescontoAsync(decimal pPreco, decimal pPercentualDesconto, CancellationToken pCancelamento = default)
        // FormattableString: {pPreco} e {pPercentualDesconto} viram PARÂMETROS SQL, nunca texto concatenado —
        // é o que impede SQL injection. A coluna se chama "Value" porque é o nome que o EF espera em
        // SqlQuery de tipo simples.
        => Database
            .SqlQuery<decimal>($"SELECT MODxFN_PrecoComDesconto({pPreco}, {pPercentualDesconto}) AS Value")
            .SingleAsync(pCancelamento);

    /// <summary>
    /// A function DENTRO de uma consulta LINQ: lista os exemplos com o preço com desconto calculado pelo banco,
    /// linha a linha, num único comando SQL.
    /// </summary>
    public async Task<IReadOnlyList<ExemploComDescontoLinha>> ListarExemplosComDescontoAsync(decimal pPercentualDesconto, CancellationToken pCancelamento = default)
        => await MODxExemplo
            .AsNoTracking()
            .OrderBy(e => e.Nome)
            .Select(e => new ExemploComDescontoLinha(e.MODxExemploID, e.Nome, e.Preco, PrecoComDesconto(e.Preco, pPercentualDesconto)))
            .ToListAsync(pCancelamento);

    // ── Exemplo 2 — PROCEDURE: recebe parâmetro e devolve uma lista ──────────────────────────────

    /// <summary>
    /// Executa a procedure <c>MODxSP_ListarExemplosPorSituacao</c> e devolve as linhas dela.
    /// </summary>
    /// <remarks>
    /// <c>CALL</c> não pode ser "embrulhado" em outra consulta. Por isso o resultado é lido direto com
    /// <c>ToListAsync</c>: qualquer <c>Where</c>/<c>OrderBy</c> no LINQ antes dele faria o EF tentar compor
    /// SQL em volta do CALL, e o MySQL recusaria. Filtro e ordem ficam DENTRO da procedure.
    /// </remarks>
    public async Task<IReadOnlyList<ExemploPorSituacaoLinha>> ListarExemplosPorSituacaoAsync(MODxSituacao pSituacao, CancellationToken pCancelamento = default)
        => await Database
            .SqlQuery<ExemploPorSituacaoLinha>($"CALL MODxSP_ListarExemplosPorSituacao({(short)pSituacao})")
            .ToListAsync(pCancelamento);

    /// <summary>
    /// Registra no modelo do EF a function do banco, para o LINQ saber traduzir <see cref="PrecoComDesconto"/>.
    /// Chamado pelo OnModelCreating.
    /// </summary>
    private static void ConfigurarRotinas(ModelBuilder pBuilder)
        => pBuilder.HasDbFunction(typeof(MODxDBContext).GetMethod(nameof(PrecoComDesconto))!)
                   .HasName(FunctionPrecoComDesconto);
}
