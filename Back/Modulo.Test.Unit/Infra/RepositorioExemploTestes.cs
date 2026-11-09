using Modulo.Common.Contratos;
using Modulo.Common.Lookups;
using Modulo.Infra.Persistencia.Repositorios;

namespace Modulo.Test.Unit.Infra;

public sealed class RepositorioExemploTestes : IDisposable
{
    private readonly BancoSQLiteMemoria _Banco = new();
    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    public void Dispose() => _Banco.Dispose();

    private RepositorioExemplo NovoRepositorio() => new(_Banco.NovoContexto());

    [Fact]
    public async Task Incluir_DepoisObter_DevolveODTOComADescricaoDaSituacao()
    {
        var id = await NovoRepositorio().IncluirAsync(new ExemploGravacaoDTO("Caneta", 3.5m, MODxSituacao.Inativo), Cancelamento);

        var lido = await NovoRepositorio().ObterAsync(id, Cancelamento);

        Assert.NotNull(lido);
        Assert.Equal(new ExemploDTO(id, "Caneta", 3.5m, MODxSituacao.Inativo, "Inativo"), lido);
    }

    [Fact]
    public async Task Listar_DevolveEmOrdemDeNome()
    {
        var repositorio = NovoRepositorio();
        foreach (var nome in new[] { "Caderno", "Apontador", "Borracha" })
            await repositorio.IncluirAsync(new ExemploGravacaoDTO(nome, 1m, MODxSituacao.Ativo), Cancelamento);

        var lista = await NovoRepositorio().ListarAsync(Cancelamento);

        Assert.Equal(["Apontador", "Borracha", "Caderno"], lista.Select(e => e.Nome));
    }

    [Fact]
    public async Task ExisteNome_IgnorandoOProprioRegistro_NaoSeAcusa()
    {
        var id = await NovoRepositorio().IncluirAsync(new ExemploGravacaoDTO("Caneta", 1m, MODxSituacao.Ativo), Cancelamento);

        Assert.True(await NovoRepositorio().ExisteNomeAsync("Caneta", null, Cancelamento));
        Assert.False(await NovoRepositorio().ExisteNomeAsync("Caneta", id, Cancelamento));
        Assert.False(await NovoRepositorio().ExisteNomeAsync("Lápis", null, Cancelamento));
    }

    [Fact]
    public async Task Alterar_Existente_PersisteEInexistenteDevolveFalse()
    {
        var id = await NovoRepositorio().IncluirAsync(new ExemploGravacaoDTO("Caneta", 1m, MODxSituacao.Ativo), Cancelamento);

        Assert.True(await NovoRepositorio().AlterarAsync(id, new ExemploGravacaoDTO("Caneta azul", 2m, MODxSituacao.Inativo), Cancelamento));
        Assert.False(await NovoRepositorio().AlterarAsync(Guid.NewGuid(), new ExemploGravacaoDTO("X", 1m, MODxSituacao.Ativo), Cancelamento));

        var lido = await NovoRepositorio().ObterAsync(id, Cancelamento);
        Assert.Equal("Caneta azul", lido?.Nome);
        Assert.Equal(2m, lido?.Preco);
    }

    [Fact]
    public async Task Excluir_Existente_RemoveESegundaVezDevolveFalse()
    {
        var id = await NovoRepositorio().IncluirAsync(new ExemploGravacaoDTO("Caneta", 1m, MODxSituacao.Ativo), Cancelamento);

        Assert.True(await NovoRepositorio().ExcluirAsync(id, Cancelamento));
        Assert.False(await NovoRepositorio().ExcluirAsync(id, Cancelamento));
        Assert.Null(await NovoRepositorio().ObterAsync(id, Cancelamento));
    }
}
