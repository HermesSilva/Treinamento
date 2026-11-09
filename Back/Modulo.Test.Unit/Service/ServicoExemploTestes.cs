using Modulo.Common.Contratos;
using Modulo.Common.Excecoes;
using Modulo.Common.Lookups;
using Modulo.Service.Servicos;
using Modulo.Test.Unit.Falsos;

namespace Modulo.Test.Unit.Service;

public sealed class ServicoExemploTestes
{
    private readonly RepositorioExemploFalso _Repositorio = new();
    private readonly ServicoExemplo _Servico;
    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    public ServicoExemploTestes() => _Servico = new ServicoExemplo(_Repositorio);

    [Fact]
    public async Task Incluir_DadosValidos_GravaComNomeSemEspacosNasPontas()
    {
        var id = await _Servico.IncluirAsync(new ExemploGravacaoDTO("  Caneta  ", 3.5m, MODxSituacao.Ativo), Cancelamento);

        var gravado = Assert.Single(_Repositorio.Itens);
        Assert.Equal(id, gravado.ID);
        Assert.Equal("Caneta", gravado.Nome);
        Assert.Equal(3.5m, gravado.Preco);
    }

    [Fact]
    public async Task Incluir_VariosCamposInvalidos_DevolveTodosOsErrosDeUmaVez()
    {
        var erro = await Assert.ThrowsAsync<NegocioExcecao>(() =>
            _Servico.IncluirAsync(new ExemploGravacaoDTO("   ", -1m, (MODxSituacao)99), Cancelamento));

        Assert.Equal(["Nome", "Preco", "Situacao"], erro.Campos.Keys.Order());
        Assert.All(erro.Campos.Values, mensagens => Assert.NotEmpty(Assert.Single(mensagens)));
        Assert.Equal(0, _Repositorio.Gravacoes);
    }

    [Fact]
    public async Task Incluir_NomeAcimaDe120_RecusaInformandoOTamanho()
    {
        var erro = await Assert.ThrowsAsync<NegocioExcecao>(() =>
            _Servico.IncluirAsync(new ExemploGravacaoDTO(new string('x', 121), 1m, MODxSituacao.Ativo), Cancelamento));

        Assert.Contains("121", Assert.Single(erro.Campos["Nome"]));
    }

    [Fact]
    public async Task Incluir_NomeRepetido_RecusaNoCampoNome()
    {
        _Repositorio.Semear("Caneta");

        var erro = await Assert.ThrowsAsync<NegocioExcecao>(() =>
            _Servico.IncluirAsync(new ExemploGravacaoDTO("caneta", 1m, MODxSituacao.Ativo), Cancelamento));

        Assert.Contains("Caneta", Assert.Single(erro.Campos["Nome"]), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, _Repositorio.Gravacoes);
    }

    [Fact]
    public async Task Alterar_MantendoOProprioNome_NaoAcusaDuplicidade()
    {
        var existente = _Repositorio.Semear("Caneta", 1m);

        await _Servico.AlterarAsync(existente.ID, new ExemploGravacaoDTO("Caneta", 2m, MODxSituacao.Inativo), Cancelamento);

        var alterado = Assert.Single(_Repositorio.Itens);
        Assert.Equal(2m, alterado.Preco);
        Assert.Equal(MODxSituacao.Inativo, alterado.Situacao);
    }

    [Fact]
    public async Task Alterar_Inexistente_LancaNaoEncontrado()
        => await Assert.ThrowsAsync<NaoEncontradoExcecao>(() =>
            _Servico.AlterarAsync(Guid.NewGuid(), new ExemploGravacaoDTO("Caneta", 1m, MODxSituacao.Ativo), Cancelamento));

    [Fact]
    public async Task Obter_Inexistente_LancaNaoEncontradoComOID()
    {
        var id = Guid.NewGuid();
        var erro = await Assert.ThrowsAsync<NaoEncontradoExcecao>(() => _Servico.ObterAsync(id, Cancelamento));
        Assert.Contains(id.ToString(), erro.Message);
    }

    [Fact]
    public async Task Excluir_Existente_RemoveESegundaVezLancaNaoEncontrado()
    {
        var existente = _Repositorio.Semear("Caneta");

        await _Servico.ExcluirAsync(existente.ID, Cancelamento);

        Assert.Empty(_Repositorio.Itens);
        await Assert.ThrowsAsync<NaoEncontradoExcecao>(() => _Servico.ExcluirAsync(existente.ID, Cancelamento));
    }
}
