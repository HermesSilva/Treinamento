namespace Treinamento.Core.Relatorios;

/// <summary>Um relatório pronto para baixar: o conteúdo, o tipo (MIME) e o nome do arquivo.</summary>
public sealed record ArquivoRelatorio(byte[] Conteudo, string TipoConteudo, string NomeArquivo)
{
    public const string TipoPdf = "application/pdf";
    public const string TipoCsv = "text/csv";
}
