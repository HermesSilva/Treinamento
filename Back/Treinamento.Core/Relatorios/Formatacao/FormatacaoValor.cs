using System.Globalization;

using Treinamento.Core.Relatorios.Definicao;

namespace Treinamento.Core.Relatorios.Formatacao;

/// <summary>
/// Formata valores em pt-BR. São DOIS jeitos, de propósito:
/// <list type="bullet">
/// <item><b>PDF</b> é para ler: separador de milhar, "R$", porcentagem com símbolo.</item>
/// <item><b>CSV</b> é para o Excel CALCULAR: sem separador de milhar e sem "R$" (senão o Excel pt-BR lê como
/// texto e não soma), vírgula decimal (é o que o Excel pt-BR espera).</item>
/// </list>
/// </summary>
internal static class FormatacaoValor
{
    internal static readonly CultureInfo PtBR = CultureInfo.GetCultureInfo("pt-BR");

    internal static string ParaPdf(object? pValor, TipoColuna pTipo)
    {
        if (pValor is null or DBNull)
            return string.Empty;

        return pTipo switch
        {
            TipoColuna.Inteiro => ParaDecimal(pValor).ToString("N0", PtBR),
            TipoColuna.Decimal => ParaDecimal(pValor).ToString("N2", PtBR),
            TipoColuna.Moeda => ParaDecimal(pValor).ToString("C2", PtBR),
            TipoColuna.Porcentagem => ParaDecimal(pValor).ToString("P2", PtBR),
            TipoColuna.Data => ParaData(pValor, "dd/MM/yyyy"),
            TipoColuna.DataHora => ParaData(pValor, "dd/MM/yyyy HH:mm"),
            _ => pValor.ToString() ?? string.Empty,
        };
    }

    internal static string ParaCsv(object? pValor, TipoColuna pTipo)
    {
        if (pValor is null or DBNull)
            return string.Empty;

        return pTipo switch
        {
            TipoColuna.Inteiro => ParaDecimal(pValor).ToString("0", PtBR),
            TipoColuna.Decimal or TipoColuna.Moeda => ParaDecimal(pValor).ToString("0.00", PtBR),
            TipoColuna.Porcentagem => (ParaDecimal(pValor) * 100m).ToString("0.00", PtBR) + "%",
            TipoColuna.Data => ParaData(pValor, "dd/MM/yyyy"),
            TipoColuna.DataHora => ParaData(pValor, "dd/MM/yyyy HH:mm:ss"),
            _ => pValor.ToString() ?? string.Empty,
        };
    }

    internal static decimal ParaDecimal(object? pValor) => pValor switch
    {
        null or DBNull => 0m,
        decimal d => d,
        int i => i,
        long l => l,
        short s => s,
        double db => (decimal)db,
        float f => (decimal)f,
        _ => throw new InvalidOperationException(
            $"A coluna numérica recebeu um valor do tipo {pValor.GetType().Name} ('{pValor}'). " +
            "O seletor da coluna deve devolver um número (decimal, int, long, short, double ou float)."),
    };

    private static string ParaData(object pValor, string pFormato) => pValor switch
    {
        // Valor em UTC (como as colunas de auditoria) aparece no horário de quem lê.
        DateTime { Kind: DateTimeKind.Utc } utc => utc.ToLocalTime().ToString(pFormato, PtBR),
        DateTime dt => dt.ToString(pFormato, PtBR),
        DateTimeOffset dto => dto.ToLocalTime().ToString(pFormato, PtBR),
        DateOnly d => d.ToString(pFormato.Replace(" HH:mm:ss", string.Empty).Replace(" HH:mm", string.Empty), PtBR),
        _ => pValor.ToString() ?? string.Empty,
    };
}
