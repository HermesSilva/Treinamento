const MOEDA = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' });

/** Valor em reais, no formato brasileiro (R$ 1.234,56). */
export function formatarMoeda(pValor: number): string {
  return MOEDA.format(pValor);
}
