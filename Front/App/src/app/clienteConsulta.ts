import { QueryClient } from '@tanstack/react-query';

import { ApiErro } from '@/core/api/ApiErro';

/**
 * Cache de dados do servidor. Não repete pedido recusado pelo back (4xx): a resposta não muda
 * repetindo. Falha de rede ou 5xx tenta mais uma vez.
 */
export const clienteConsulta = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30_000,
      refetchOnWindowFocus: false,
      retry: (pTentativas, pErro) =>
        !(pErro instanceof ApiErro && pErro.status >= 400 && pErro.status < 500) && pTentativas < 1,
    },
    mutations: { retry: false },
  },
});
