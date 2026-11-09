import { createBrowserRouter } from 'react-router';

import { Casca } from '@/core/layout/Casca';
import { ErroDeRotaPagina } from '@/paginas/ErroDeRotaPagina';
import { NaoEncontradaPagina } from '@/paginas/NaoEncontradaPagina';
import { PainelPagina } from '@/paginas/PainelPagina';
import { SobrePagina } from '@/paginas/SobrePagina';

/**
 * Rotas do front. O MENU não sai daqui — vem do back (`GET /api/menu`); cada `Rota` citada lá tem
 * de existir aqui. As telas de módulo carregam sob demanda (`lazy`): o bundle inicial fica só com a casca.
 */
export const rotas = createBrowserRouter([
  {
    path: '/',
    element: <Casca />,
    errorElement: <ErroDeRotaPagina />,
    children: [
      {
        errorElement: <ErroDeRotaPagina />,
        children: [
          { index: true, element: <PainelPagina /> },
          { path: 'sobre', element: <SobrePagina /> },
          {
            path: 'modulo/exemplos',
            lazy: async () => ({ Component: (await import('@/modulos/modulo/exemplo/ExemplosPagina')).ExemplosPagina }),
          },
          {
            path: 'modulo/exemplos/novo',
            lazy: async () => ({ Component: (await import('@/modulos/modulo/exemplo/ExemploFormPagina')).ExemploFormPagina }),
          },
          {
            path: 'modulo/exemplos/:id',
            lazy: async () => ({ Component: (await import('@/modulos/modulo/exemplo/ExemploFormPagina')).ExemploFormPagina }),
          },
          {
            path: 'relatorios/exemplos',
            lazy: async () => ({ Component: (await import('@/modulos/relatorios/exemplos/RelatorioExemplosPagina')).RelatorioExemplosPagina }),
          },
          { path: '*', element: <NaoEncontradaPagina /> },
        ],
      },
    ],
  },
]);
