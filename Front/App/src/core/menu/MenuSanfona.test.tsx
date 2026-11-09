import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';

import { MenuSanfona } from './MenuSanfona';
import type { MenuGrupo } from './tipos';

const GRUPOS: MenuGrupo[] = [
  { id: 'inicio', titulo: 'Início', icone: 'house', itens: [{ id: 'painel', titulo: 'Painel', rota: '/', icone: '' }] },
  {
    id: 'modulo', titulo: 'Módulo', icone: 'boxes',
    itens: [{ id: 'exemplos', titulo: 'Exemplos', rota: '/modulo/exemplos', icone: 'list' }],
  },
];

function montar(pCaminho = '/sobre') {
  return render(
    <MemoryRouter initialEntries={[pCaminho]}>
      <MenuSanfona grupos={GRUPOS} />
    </MemoryRouter>,
  );
}

describe('MenuSanfona', () => {
  it('nasce com as seções fechadas quando a rota não é de nenhuma', () => {
    montar();
    expect(screen.getByRole('button', { name: 'Módulo' })).toHaveAttribute('aria-expanded', 'false');
  });

  it('abre e fecha a seção pelo cabeçalho', async () => {
    montar();
    const cabecalho = screen.getByRole('button', { name: 'Módulo' });
    await userEvent.click(cabecalho);
    expect(cabecalho).toHaveAttribute('aria-expanded', 'true');
    expect(screen.getByRole('link', { name: 'Exemplos' })).toBeVisible();
    await userEvent.click(cabecalho);
    expect(cabecalho).toHaveAttribute('aria-expanded', 'false');
  });

  it('abre sozinha a seção da rota atual e marca o item ativo', () => {
    montar('/modulo/exemplos');
    expect(screen.getByRole('button', { name: 'Módulo' })).toHaveAttribute('aria-expanded', 'true');
    expect(screen.getByRole('link', { name: 'Exemplos' })).toHaveAttribute('aria-current', 'page');
  });

  it('anda entre cabeçalhos pelas setas', async () => {
    montar();
    screen.getByRole('button', { name: 'Início' }).focus();
    await userEvent.keyboard('{ArrowDown}');
    expect(screen.getByRole('button', { name: 'Módulo' })).toHaveFocus();
    await userEvent.keyboard('{ArrowDown}');
    expect(screen.getByRole('button', { name: 'Início' })).toHaveFocus();
  });
});
