import { useQuery } from '@tanstack/react-query';

import { api } from '@/core/api/cliente';
import type { MenuGrupo } from './tipos';

/** O menu vem do back (`GET /api/menu`, lista estática) — o front não tem menu próprio. */
export function useMenu() {
  return useQuery({
    queryKey: ['menu'],
    queryFn: ({ signal }) => api.get<MenuGrupo[]>('/menu', signal),
    staleTime: Infinity,
  });
}
