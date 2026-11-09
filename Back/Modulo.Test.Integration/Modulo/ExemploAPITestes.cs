using System.Net;
using System.Net.Http.Json;

using Modulo.Test.Integration.Infra;

namespace Modulo.Test.Integration.Modulo;

/// <summary>
/// O CRUD de Exemplo pela API, como o front o usa: um PIPELINE stateful — incluir, achar na lista,
/// editar, ser recusado, excluir — em que cada passo parte do estado deixado pelo anterior.
/// </summary>
public sealed class ExemploAPITestes(FabricaAPI pFabrica)
{
    private const string Rota = "/api/modulo/exemplos";
    private readonly HttpClient _Cliente = pFabrica.CreateClient();
    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    private sealed record Exemplo(Guid ID, string Nome, decimal Preco, short Situacao, string SituacaoDescricao);
    private sealed record Gravacao(string Nome, decimal Preco, short Situacao);
    private sealed record Criado(Guid ID);
    private sealed record Opcao(short ID, string Descricao);

    /// <summary>Nome que nenhum outro teste usa — a base é compartilhada pela corrida inteira.</summary>
    private static string NomeUnico(string pBase) => $"{pBase} {Guid.NewGuid():N}";

    [Fact]
    public async Task Pipeline_IncluirListarEditarExcluir()
    {
        var nome = NomeUnico("Caneta");

        // 1. Inclui — 201 com Location do item.
        var inclusao = await _Cliente.PostAsJsonAsync(Rota, new Gravacao($"  {nome}  ", 3.50m, 1), Cancelamento);
        Assert.Equal(HttpStatusCode.Created, inclusao.StatusCode);
        Assert.NotNull(inclusao.Headers.Location);
        var id = (await inclusao.Content.ReadFromJsonAsync<Criado>(Cancelamento))!.ID;

        // 2. Aparece na lista, com o nome sem espaços nas pontas e a situação descrita.
        var lista = await _Cliente.GetFromJsonAsync<List<Exemplo>>(Rota, Cancelamento);
        var listado = Assert.Single(lista!, e => e.ID == id);
        Assert.Equal(nome, listado.Nome);
        Assert.Equal("Ativo", listado.SituacaoDescricao);

        // 3. Edita — 204 — e a leitura do item reflete a mudança.
        var alteracao = await _Cliente.PutAsJsonAsync($"{Rota}/{id}", new Gravacao(nome, 7.25m, 2), Cancelamento);
        Assert.Equal(HttpStatusCode.NoContent, alteracao.StatusCode);
        var lido = await _Cliente.GetFromJsonAsync<Exemplo>($"{Rota}/{id}", Cancelamento);
        Assert.Equal(7.25m, lido!.Preco);
        Assert.Equal("Inativo", lido.SituacaoDescricao);

        // 4. Exclui — 204 — e daí em diante o item não existe: 404 na leitura e na nova exclusão.
        Assert.Equal(HttpStatusCode.NoContent, (await _Cliente.DeleteAsync($"{Rota}/{id}", Cancelamento)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _Cliente.GetAsync($"{Rota}/{id}", Cancelamento)).StatusCode);
        var reexclusao = await _Cliente.DeleteAsync($"{Rota}/{id}", Cancelamento);
        Assert.Equal(HttpStatusCode.NotFound, reexclusao.StatusCode);
        var problema = await reexclusao.Content.ReadFromJsonAsync<Problema>(Cancelamento);
        Assert.Contains(id.ToString(), problema?.Title);
    }

    [Fact]
    public async Task Incluir_ComTodosOsCamposInvalidos_Devolve422ComUmErroPorCampo()
    {
        var resposta = await _Cliente.PostAsJsonAsync(Rota, new Gravacao("", -1m, 99), Cancelamento);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<Problema>(Cancelamento);
        Assert.False(string.IsNullOrWhiteSpace(problema?.Title));
        Assert.Equal(["Nome", "Preco", "Situacao"], problema!.Errors!.Keys.Order());
    }

    [Fact]
    public async Task Incluir_NomeJaUsado_Devolve422NoCampoNome()
    {
        var nome = NomeUnico("Lápis");
        (await _Cliente.PostAsJsonAsync(Rota, new Gravacao(nome, 1m, 1), Cancelamento)).EnsureSuccessStatusCode();

        var repetida = await _Cliente.PostAsJsonAsync(Rota, new Gravacao(nome, 2m, 1), Cancelamento);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, repetida.StatusCode);
        var problema = await repetida.Content.ReadFromJsonAsync<Problema>(Cancelamento);
        Assert.Contains(nome, Assert.Single(problema!.Errors!["Nome"]));
    }

    [Fact]
    public async Task Alterar_Inexistente_Devolve404()
    {
        var resposta = await _Cliente.PutAsJsonAsync($"{Rota}/{Guid.NewGuid()}", new Gravacao(NomeUnico("X"), 1m, 1), Cancelamento);
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Situacoes_SaemDoEnumComDescricao()
    {
        var opcoes = await _Cliente.GetFromJsonAsync<List<Opcao>>("/api/modulo/situacoes", Cancelamento);

        Assert.Equal([new Opcao(1, "Ativo"), new Opcao(2, "Inativo")], opcoes);
    }
}
