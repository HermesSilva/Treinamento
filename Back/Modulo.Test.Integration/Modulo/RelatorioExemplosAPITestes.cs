using System.Net;
using System.Net.Http.Json;
using System.Text;

using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

using Modulo.Test.Integration.Infra;

namespace Modulo.Test.Integration.Modulo;

/// <summary>
/// O relatório pela API, como o front o pede: inclui exemplos com nome ÚNICO desta corrida e filtra por esse
/// nome, para o resultado não depender do que outros testes gravaram.
/// </summary>
public sealed class RelatorioExemplosAPITestes(FabricaAPI pFabrica)
{
    private const string Rota = "/api/modulo/relatorios/exemplos";
    private readonly HttpClient _Cliente = pFabrica.CreateClient();
    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    private sealed record Gravacao(string Nome, decimal Preco, short Situacao);

    private async Task<string> SemearAsync()
    {
        var marca = $"Rel{Guid.NewGuid():N}"[..14];
        foreach (var (nome, preco, situacao) in new[] { ("Caneta", 3.50m, (short)1), ("Borracha", 1.99m, (short)1), ("Lápis", 1.00m, (short)2) })
            (await _Cliente.PostAsJsonAsync("/api/modulo/exemplos", new Gravacao($"{marca} {nome}", preco, situacao), Cancelamento)).EnsureSuccessStatusCode();
        return marca;
    }

    [Fact]
    public async Task Csv_ArquivoLinearComNomeETipo()
    {
        var marca = await SemearAsync();

        var resposta = await _Cliente.GetAsync($"{Rota}/csv?nome={marca}", Cancelamento);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("text/csv", resposta.Content.Headers.ContentType?.MediaType);
        Assert.Matches(@"^relatorio-exemplos-por-situacao-\d{8}-\d{6}\.csv$", resposta.Content.Headers.ContentDisposition?.FileNameStar ?? resposta.Content.Headers.ContentDisposition?.FileName);

        var bytes = await resposta.Content.ReadAsByteArrayAsync(Cancelamento);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes[..3]);
        var linhas = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("Situação;Nome;Criado em;Preço", linhas[0]);
        Assert.Equal(4, linhas.Length);
        Assert.StartsWith($"Ativo;{marca} Borracha;", linhas[1]);
        Assert.StartsWith($"Ativo;{marca} Caneta;", linhas[2]);
        Assert.StartsWith($"Inativo;{marca} Lápis;", linhas[3]);
    }

    [Fact]
    public async Task Pdf_QuebraPorSituacaoComSubtotaisETotalGeral()
    {
        var marca = await SemearAsync();

        var resposta = await _Cliente.GetAsync($"{Rota}/pdf?nome={marca}", Cancelamento);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("application/pdf", resposta.Content.Headers.ContentType?.MediaType);
        var texto = TextoDoPdf(await resposta.Content.ReadAsByteArrayAsync(Cancelamento));
        Assert.Contains($"Filtros: Nome contém \"{marca}\"", texto);
        Assert.Contains("Situação: Ativo", texto);
        Assert.Matches(@"Subtotal Ativo — 2 registros\s+R\$ 5,49", texto);
        Assert.Matches(@"Subtotal Inativo — 1 registro\s+R\$ 1,00", texto);
        Assert.Matches(@"Total geral — 3 registros\s+R\$ 6,49", texto);
    }

    [Fact]
    public async Task Pdf_FiltroPorSituacao_SoOGrupoPedido()
    {
        var marca = await SemearAsync();

        var texto = TextoDoPdf(await _Cliente.GetByteArrayAsync($"{Rota}/pdf?situacao=2&nome={marca}", Cancelamento));

        Assert.Contains("Situação: Inativo", texto);
        Assert.DoesNotContain("Situação: Ativo", texto);
        Assert.Matches(@"Total geral — 1 registro\s+R\$ 1,00", texto);
    }

    [Fact]
    public async Task FiltroInvalido_422ComOCampo()
    {
        var resposta = await _Cliente.GetAsync($"{Rota}/pdf?situacao=99", Cancelamento);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<Problema>(Cancelamento);
        Assert.Contains("Situacao", problema!.Errors!.Keys);
    }

    [Fact]
    public async Task FiltroQueNemENumero_400ComMensagemEmPortugues()
    {
        var resposta = await _Cliente.GetAsync($"{Rota}/csv?situacao=abc", Cancelamento);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<Problema>(Cancelamento);
        Assert.Contains("O valor 'abc' não é válido", string.Join(" ", problema!.Errors!.Values.SelectMany(v => v)));
    }

    private static string TextoDoPdf(byte[] pPdf)
    {
        using var pdf = new PdfDocument(new PdfReader(new MemoryStream(pPdf)));
        return string.Join("\n", Enumerable.Range(1, pdf.GetNumberOfPages()).Select(i => PdfTextExtractor.GetTextFromPage(pdf.GetPage(i))))
                     .Replace(' ', ' ');
    }
}
