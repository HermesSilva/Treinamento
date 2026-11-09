namespace Treinamento.Core.Relatorios.Definicao;

/// <summary>
/// Tipo do dado de uma coluna. Define o FORMATO no PDF e no CSV, o alinhamento padrão e se a coluna pode
/// ser totalizada (só os numéricos).
/// </summary>
public enum TipoColuna
{
    /// <summary>Texto livre. Alinhado à esquerda; truncado com "..." no PDF quando não cabe.</summary>
    Texto,

    /// <summary>Número inteiro (1.234 no PDF; 1234 no CSV).</summary>
    Inteiro,

    /// <summary>Número com 2 casas (1.234,56 no PDF; 1234,56 no CSV).</summary>
    Decimal,

    /// <summary>Valor em reais (R$ 1.234,56 no PDF; 1234,56 no CSV, para o Excel somar).</summary>
    Moeda,

    /// <summary>Data (dd/MM/aaaa).</summary>
    Data,

    /// <summary>Data e hora (dd/MM/aaaa HH:mm). Valor em UTC é convertido para o horário local.</summary>
    DataHora,

    /// <summary>Fração exibida como porcentagem: 0,1234 vira 12,34%.</summary>
    Porcentagem,
}
