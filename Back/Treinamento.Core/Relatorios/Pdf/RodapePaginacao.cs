using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Event;
using iText.Kernel.Pdf.Xobject;

namespace Treinamento.Core.Relatorios.Pdf;

/// <summary>
/// Desenha o rodapé de cada página: "Gerado em …" à esquerda e "Página X de Y" à direita.
/// </summary>
/// <remarks>
/// O truque do "de Y" (mesmo do CrediSIS): quando a página 1 é desenhada, ainda não se sabe quantas páginas
/// haverá. Cada página desenha um ESPAÇO RESERVADO (<see cref="PdfFormXObject"/>) onde iria o total; no fim,
/// <see cref="PreencherTotal"/> escreve o número uma vez só nesse espaço, e ele aparece em todas as páginas.
/// </remarks>
internal sealed class RodapePaginacao : AbstractPdfDocumentEventHandler
{
    private readonly PdfFont _Fonte;
    private readonly string _GeradoEm;
    private readonly PdfFormXObject _EspacoDoTotal = new(new Rectangle(0, 0, 24f, 9f));

    internal RodapePaginacao(PdfFont pFonte, DateTime pGeradoEm)
    {
        _Fonte = pFonte;
        _GeradoEm = $"Gerado em {pGeradoEm:dd/MM/yyyy HH:mm}";
        AddType(PdfDocumentEvent.END_PAGE);
    }

    protected override void OnAcceptedEvent(AbstractPdfDocumentEvent pEvento)
    {
        var evento = (PdfDocumentEvent)pEvento;
        var pagina = evento.GetPage();
        var documento = evento.GetDocument();
        var largura = pagina.GetPageSize().GetWidth();
        const float y = EstiloPdf.Margem / 2f;

        var textoPagina = $"Página {documento.GetPageNumber(pagina)} de ";
        var larguraTexto = _Fonte.GetWidth(textoPagina, EstiloPdf.FonteRodape);
        var xDireita = largura - EstiloPdf.Margem - larguraTexto - _EspacoDoTotal.GetWidth();

        var canvas = new PdfCanvas(pagina);
        canvas.BeginText().SetFontAndSize(_Fonte, EstiloPdf.FonteRodape).SetColor(EstiloPdf.TextoSuave, true)
              .MoveText(EstiloPdf.Margem, y).ShowText(_GeradoEm).EndText();
        canvas.BeginText().SetFontAndSize(_Fonte, EstiloPdf.FonteRodape).SetColor(EstiloPdf.TextoSuave, true)
              .MoveText(xDireita, y).ShowText(textoPagina).EndText();
        canvas.AddXObjectAt(_EspacoDoTotal, xDireita + larguraTexto, y - 2f);
        canvas.Release();
    }

    /// <summary>Escreve o total de páginas no espaço reservado. Chamar depois de todo o conteúdo, antes de fechar.</summary>
    internal void PreencherTotal(PdfDocument pDocumento)
    {
        var canvas = new PdfCanvas(_EspacoDoTotal, pDocumento);
        canvas.BeginText().SetFontAndSize(_Fonte, EstiloPdf.FonteRodape).SetColor(EstiloPdf.TextoSuave, true)
              .MoveText(0f, 2f).ShowText(pDocumento.GetNumberOfPages().ToString()).EndText().Release();
    }
}
