using System.Net;
using System.Text.Json;

using Modulo.Test.Integration.Infra;

namespace Modulo.Test.Integration.Launcher;

/// <summary>OpenAPI nativo + Scalar (sem Swagger), com a documentação habilitada.</summary>
public sealed class DocumentacaoAPITestes(FabricaAPI pFabrica)
{
    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    [Fact]
    public async Task OpenAPI_DocumentaTodasAsRotasDosControllers()
    {
        var resposta = await pFabrica.CreateClient().GetAsync("/openapi/v1.json", Cancelamento);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);

        using var documento = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync(Cancelamento));
        var raiz = documento.RootElement;
        Assert.StartsWith("3.", raiz.GetProperty("openapi").GetString());
        Assert.Equal("Treinamento — API", raiz.GetProperty("info").GetProperty("title").GetString());

        var rotas = raiz.GetProperty("paths").EnumerateObject().Select(p => p.Name).ToList();
        Assert.Contains("/api/saude", rotas);
        Assert.Contains("/api/menu", rotas);
        Assert.Contains("/api/modulo/situacoes", rotas);
        Assert.Contains("/api/modulo/exemplos", rotas);
        Assert.Contains("/api/modulo/exemplos/{pID}", rotas);
    }

    [Fact]
    public async Task Scalar_ServeAInterface()
    {
        var resposta = await pFabrica.CreateClient().GetAsync("/scalar", Cancelamento);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("text/html", resposta.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Swagger_NaoExiste()
    {
        var resposta = await pFabrica.CreateClient().GetAsync("/swagger/index.html", Cancelamento);
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
