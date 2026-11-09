import type { ReactElement } from 'react';
import { render } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { RouterProvider, createMemoryRouter, type RouteObject } from 'react-router';

/**
 * Renderiza uma tela como na aplicação: com TanStack Query (cliente NOVO por teste, sem retentativa)
 * e roteador em memória. `rotas` extras permitem conferir para onde a tela navegou.
 */
export function renderizarTela(pTela: ReactElement, pOpcoes: { caminho: string; padrao: string; rotas?: RouteObject[] }) {
  const cliente = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } });
  const roteador = createMemoryRouter(
    [{ path: pOpcoes.padrao, element: pTela }, ...(pOpcoes.rotas ?? [])],
    { initialEntries: [pOpcoes.caminho] },
  );

  const resultado = render(
    <QueryClientProvider client={cliente}>
      <RouterProvider router={roteador} />
    </QueryClientProvider>,
  );
  return { ...resultado, roteador };
}
