import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { QueryClientProvider } from '@tanstack/react-query';
import { RouterProvider } from 'react-router';

import { clienteConsulta } from '@/app/clienteConsulta';
import { rotas } from '@/app/rotas';
import '@/estilos/tokens.css';
import '@/estilos/global.css';

const raiz = document.getElementById('root');
if (!raiz)
  throw new Error('O elemento #root não existe no index.html: a aplicação não tem onde ser montada.');

createRoot(raiz).render(
  <StrictMode>
    <QueryClientProvider client={clienteConsulta}>
      <RouterProvider router={rotas} />
    </QueryClientProvider>
  </StrictMode>,
);
