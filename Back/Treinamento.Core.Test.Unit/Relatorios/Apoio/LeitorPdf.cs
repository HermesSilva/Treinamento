using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

namespace Treinamento.Core.Test.Unit.Relatorios.Apoio;

/// <summary>Lê o TEXTO de cada página de um PDF gerado — o teste confere o que está escrito no papel.</summary>
public static class LeitorPdf
{
    public static IReadOnlyList<string> Paginas(byte[] pPdf)
    {
        using var pdf = new PdfDocument(new PdfReader(new MemoryStream(pPdf)));
        return Enumerable.Range(1, pdf.GetNumberOfPages())
            // O .NET formata moeda pt-BR com espaço NÃO separável ("R$ 1,99"); normaliza para comparar.
            .Select(i => PdfTextExtractor.GetTextFromPage(pdf.GetPage(i)).Replace(' ', ' '))
            .ToList();
    }

    public static string Tudo(byte[] pPdf) => string.Join("\n", Paginas(pPdf));
}
