using iText.Kernel.Colors;

namespace Treinamento.Core.Relatorios.Pdf;

/// <summary>
/// Cores e tamanhos do PDF, num lugar só (como o RelatorioEstilo do CrediSIS). As cores seguem a paleta do
/// front (Front/App/src/estilos/tokens.css): o papel e a tela têm a mesma cara.
/// </summary>
internal static class EstiloPdf
{
    internal static readonly Color Primaria = WebColors.GetRGBColor("#16304F");
    internal static readonly Color Destaque = WebColors.GetRGBColor("#1F5FBF");
    internal static readonly Color CabecalhoColuna = WebColors.GetRGBColor("#DCE8FB");
    internal static readonly Color TituloGrupo = WebColors.GetRGBColor("#EEF2F7");
    internal static readonly Color Subtotal = WebColors.GetRGBColor("#DCE8FB");
    internal static readonly Color TotalGeral = WebColors.GetRGBColor("#16304F");
    internal static readonly Color LinhaAlternada = WebColors.GetRGBColor("#F5F6F8");
    internal static readonly Color Texto = WebColors.GetRGBColor("#1D2330");
    internal static readonly Color TextoSuave = WebColors.GetRGBColor("#5B6475");
    internal static readonly Color Borda = WebColors.GetRGBColor("#C8CED8");
    internal static readonly Color Branco = ColorConstants.WHITE;

    internal const string NomeSistema = "Treinamento";
    internal const float FonteSistema = 9f;
    internal const float FonteTitulo = 14f;
    internal const float FonteSubtitulo = 8.5f;
    internal const float FonteTabela = 8f;
    internal const float FonteRodape = 7f;

    /// <summary>Margem da folha, em pontos (1 cm ≈ 28,35 pt).</summary>
    internal const float Margem = 28f;

    /// <summary>Espaço reservado acima da margem inferior para o rodapé.</summary>
    internal const float AlturaRodape = 14f;
}
