using System.Text;

using Treinamento.Core.Relatorios.Definicao;
using Treinamento.Core.Relatorios.Formatacao;

namespace Treinamento.Core.Relatorios.Csv;

/// <summary>
/// Gera o CSV LINEAR do relatório: uma linha de títulos e depois UMA LINHA POR REGISTRO — sem título de
/// grupo, sem subtotal, sem total. É o formato que o Excel trata bem: filtro, tabela dinâmica, soma.
/// Total e quebra, quem quiser, faz no próprio Excel.
/// </summary>
/// <remarks>
/// Decisões, todas pensando no Excel em português:
/// <list type="bullet">
/// <item><b>Separador ";"</b> — no Excel pt-BR a vírgula é o separador DECIMAL; com "," o arquivo abre numa
/// coluna só.</item>
/// <item><b>UTF-8 com BOM</b> — sem o BOM, o Excel lê como ANSI e "Situação" vira "SituaÃ§Ã£o".</item>
/// <item><b>Quebra de linha CRLF</b> — o padrão do CSV (RFC 4180) e do Excel.</item>
/// <item><b>Aspas quando preciso</b> — campo com ";", aspas ou quebra de linha vai entre aspas, e as aspas
/// internas são dobradas (RFC 4180).</item>
/// <item><b>Proteção contra "CSV injection"</b> — texto que começa com = + - @ seria executado como FÓRMULA
/// pelo Excel; recebe um apóstrofo na frente e vira texto inofensivo.</item>
/// </list>
/// </remarks>
public static class GeradorCsv
{
    public const char Separador = ';';
    private const string QuebraLinha = "\r\n";
    private static readonly char[] _CaracteresDeFormula = ['=', '+', '-', '@', '\t', '\r'];

    public static ArquivoRelatorio Gerar<TLinha>(DefinicaoRelatorio<TLinha> pDefinicao, IReadOnlyList<TLinha> pLinhas, DateTime pGeradoEm)
    {
        pDefinicao.Validar();
        var colunas = pDefinicao.Colunas.Where(c => c.NoCsv).ToList();
        var texto = new StringBuilder();

        texto.AppendJoin(Separador, colunas.Select(c => Escapar(c.Titulo))).Append(QuebraLinha);

        foreach (var linha in pLinhas)
        {
            texto.AppendJoin(Separador, colunas.Select(c => Celula(c, linha))).Append(QuebraLinha);
        }

        var conteudo = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        var bytes = conteudo.GetPreamble().Concat(conteudo.GetBytes(texto.ToString())).ToArray();
        return new ArquivoRelatorio(bytes, ArquivoRelatorio.TipoCsv, $"{pDefinicao.NomeArquivo}-{pGeradoEm:yyyyMMdd-HHmmss}.csv");
    }

    private static string Celula<TLinha>(ColunaRelatorio<TLinha> pColuna, TLinha pLinha)
    {
        var valor = FormatacaoValor.ParaCsv(pColuna.Valor(pLinha), pColuna.Tipo);
        if (pColuna.Tipo == TipoColuna.Texto && valor.Length > 0 && _CaracteresDeFormula.Contains(valor[0]))
            valor = "'" + valor;
        return Escapar(valor);
    }

    private static string Escapar(string pValor)
    {
        var precisaAspas = pValor.IndexOfAny([Separador, '"', '\r', '\n']) >= 0
                           || (pValor.Length > 0 && (char.IsWhiteSpace(pValor[0]) || char.IsWhiteSpace(pValor[^1])));
        return precisaAspas ? $"\"{pValor.Replace("\"", "\"\"")}\"" : pValor;
    }
}
