using System.Net;
using System.Net.Http.Json;

using Modulo.Test.Integration.Infra;

namespace Modulo.Test.Integration.Launcher;

public sealed class LauncherTestes(FabricaAPI pFabrica)
{
    private sealed record Saude(string Situacao, string? Versao);
    private sealed record Item(string ID, string Titulo, string Rota, string Icone);
    private sealed record Grupo(string ID, string Titulo, string Icone, List<Item> Itens);

    [Fact]
    public async Task Saude_RespondeOkComAVersao()
    {
        var saude = await pFabrica.CreateClient().GetFromJsonAsync<Saude>("/api/saude", TestContext.Current.CancellationToken);

        Assert.Equal("ok", saude?.Situacao);
        Assert.False(string.IsNullOrWhiteSpace(saude?.Versao));
    }

    [Fact]
    public async Task Menu_GruposComItensDeRotaAbsolutaEIDsUnicos()
    {
        var resposta = await pFabrica.CreateClient().GetAsync("/api/menu", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);

        var grupos = await resposta.Content.ReadFromJsonAsync<List<Grupo>>(TestContext.Current.CancellationToken);

        Assert.NotNull(grupos);
        Assert.NotEmpty(grupos);
        Assert.All(grupos, g => Assert.NotEmpty(g.Itens));
        var itens = grupos.SelectMany(g => g.Itens).ToList();
        Assert.All(itens, i => Assert.StartsWith("/", i.Rota));
        Assert.Equal(itens.Count, itens.Select(i => i.ID).Distinct().Count());
        Assert.Equal(grupos.Count, grupos.Select(g => g.ID).Distinct().Count());
    }

    [Fact]
    public async Task RotaDesconhecida_Devolve404()
    {
        var resposta = await pFabrica.CreateClient().GetAsync("/api/nao-existe", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
