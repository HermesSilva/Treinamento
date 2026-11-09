import { useMutation } from '@tanstack/react-query';

import { api } from '@/core/api/cliente';

/** Filtros do relatório (espelho de FiltroRelatorioExemplos no back). Vazio = sem filtro. */
export interface FiltroRelatorioExemplos {
  situacao: string;
  nome: string;
}

export type FormatoRelatorio = 'pdf' | 'csv';

/** Monta a URL com só os filtros preenchidos: `/modulo/relatorios/exemplos/pdf?situacao=1&nome=cane`. */
export function rotaDoRelatorio(pFormato: FormatoRelatorio, pFiltro: FiltroRelatorioExemplos): string {
  const parametros = new URLSearchParams();
  if (pFiltro.situacao)
    parametros.set('situacao', pFiltro.situacao);
  if (pFiltro.nome.trim())
    parametros.set('nome', pFiltro.nome.trim());
  const consulta = parametros.toString();
  return `/modulo/relatorios/exemplos/${pFormato}${consulta ? `?${consulta}` : ''}`;
}

/**
 * Gera o relatório no formato pedido. É uma MUTAÇÃO (e não uma consulta em cache) porque cada clique é uma
 * emissão nova: o arquivo traz o momento em que foi gerado.
 */
export function useGerarRelatorioExemplos() {
  return useMutation({
    mutationFn: ({ formato, filtro }: { formato: FormatoRelatorio; filtro: FiltroRelatorioExemplos }) =>
      api.baixar(rotaDoRelatorio(formato, filtro), `relatorio-exemplos.${formato}`),
  });
}
