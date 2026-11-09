namespace Modulo.Common.Contratos;

/// <summary>Uma linha do relatório de exemplos: o que o relatório mostra de cada exemplo.</summary>
/// <param name="Situacao">Descrição da situação (é a chave da quebra no PDF).</param>
/// <param name="Nome">Nome do exemplo.</param>
/// <param name="Preco">Preço (totalizado no PDF).</param>
/// <param name="CriadoEm">Quando foi criado, em UTC (o relatório mostra no horário local).</param>
public sealed record ExemploRelatorioLinha(string Situacao, string Nome, decimal Preco, DateTime CriadoEm);
