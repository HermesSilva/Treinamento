import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

import { api } from '@/core/api/cliente';
import type { Exemplo, ExemploGravacao, OpcaoSituacao } from './tipos';

const ROTA = '/modulo/exemplos';

/** Chaves do cache do TanStack Query: uma fábrica só, para invalidar sem errar o nome. */
export const chavesExemplo = {
  todos: ['modulo', 'exemplos'] as const,
  lista: () => [...chavesExemplo.todos, 'lista'] as const,
  item: (pID: string) => [...chavesExemplo.todos, 'item', pID] as const,
  situacoes: ['modulo', 'situacoes'] as const,
};

export function useExemplos() {
  return useQuery({
    queryKey: chavesExemplo.lista(),
    queryFn: ({ signal }) => api.get<Exemplo[]>(ROTA, signal),
  });
}

export function useExemplo(pID: string | undefined) {
  return useQuery({
    queryKey: chavesExemplo.item(pID ?? ''),
    queryFn: ({ signal }) => api.get<Exemplo>(`${ROTA}/${pID}`, signal),
    enabled: Boolean(pID),
  });
}

export function useSituacoes() {
  return useQuery({
    queryKey: chavesExemplo.situacoes,
    queryFn: ({ signal }) => api.get<OpcaoSituacao[]>('/modulo/situacoes', signal),
    staleTime: Infinity,
  });
}

/** Inclui (sem `id`) ou altera (com `id`). Ao terminar, invalida a lista e o item. */
export function useGravarExemplo(pID: string | undefined) {
  const cliente = useQueryClient();
  return useMutation({
    mutationFn: async (pDados: ExemploGravacao): Promise<void> => {
      if (pID)
        await api.put(`${ROTA}/${pID}`, pDados);
      else
        await api.post<{ id: string }>(ROTA, pDados);
    },
    onSuccess: () => cliente.invalidateQueries({ queryKey: chavesExemplo.todos }),
  });
}

export function useExcluirExemplo() {
  const cliente = useQueryClient();
  return useMutation({
    mutationFn: (pID: string) => api.delete(`${ROTA}/${pID}`),
    onSuccess: () => cliente.invalidateQueries({ queryKey: chavesExemplo.todos }),
  });
}
