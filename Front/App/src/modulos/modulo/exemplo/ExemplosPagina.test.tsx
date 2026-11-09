import { screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';

import { ExemplosPagina } from './ExemplosPagina';
import type { Exemplo } from './tipos';
import { simularAPI } from '@/test/apiFalsa';
import { renderizarTela } from '@/test/renderizar';

const CANETA: Exemplo = { id: 'a1', nome: 'Caneta', preco: 3.5, situacao: 1, situacaoDescricao: 'Ativo' };
const LAPIS: Exemplo = { id: 'b2', nome: 'Lápis', preco: 1, situacao: 2, situacaoDescricao: 'Inativo' };

function montar() {
  return renderizarTela(<ExemplosPagina />, { caminho: '/modulo/exemplos', padrao: '/modulo/exemplos' });
}

describe('ExemplosPagina', () => {
  it('lista os exemplos com preço em reais e a situação descrita', async () => {
    simularAPI({ 'GET /api/modulo/exemplos': { status: 200, corpo: [CANETA, LAPIS] } });
    montar();

    const linha = (await screen.findByRole('cell', { name: 'Caneta' })).closest('tr')!;
    expect(within(linha).getByText(/R\$\s?3,50/)).toBeInTheDocument();
    expect(within(linha).getByText('Ativo')).toBeInTheDocument();
    expect(screen.getAllByRole('row')).toHaveLength(3); // cabeçalho + 2
  });

  it('filtra pelo nome sem diferenciar maiúsculas', async () => {
    simularAPI({ 'GET /api/modulo/exemplos': { status: 200, corpo: [CANETA, LAPIS] } });
    montar();
    await screen.findByRole('cell', { name: 'Caneta' });

    await userEvent.type(screen.getByRole('searchbox', { name: 'Buscar pelo nome' }), 'LÁP');

    expect(screen.queryByRole('cell', { name: 'Caneta' })).not.toBeInTheDocument();
    expect(screen.getByRole('cell', { name: 'Lápis' })).toBeInTheDocument();
  });

  it('sem cadastro, orienta a criar o primeiro', async () => {
    simularAPI({ 'GET /api/modulo/exemplos': { status: 200, corpo: [] } });
    montar();
    expect(await screen.findByText(/Ainda não há exemplos/)).toBeInTheDocument();
  });

  it('falha ao carregar mostra o motivo, não uma frase genérica', async () => {
    simularAPI({ 'GET /api/modulo/exemplos': { status: 500, corpo: { title: 'Banco indisponível: o MySQL não respondeu.' } } });
    montar();

    const alerta = await screen.findByRole('alert');
    expect(alerta).toHaveTextContent('A lista não foi carregada');
    expect(alerta).toHaveTextContent('Banco indisponível');
  });

  it('exclui só depois de confirmar, e avisa o sucesso', async () => {
    let lista = [CANETA, LAPIS];
    const { chamadas } = simularAPI({
      'GET /api/modulo/exemplos': () => ({ status: 200, corpo: lista }),
      'DELETE /api/modulo/exemplos/a1': () => { lista = [LAPIS]; return { status: 204 }; },
    });
    montar();

    await userEvent.click(await screen.findByRole('button', { name: 'Excluir Caneta' }));
    const dialogo = screen.getByRole('dialog', { name: 'Excluir exemplo' });
    expect(dialogo).toHaveTextContent('"Caneta" será excluído');
    expect(chamadas.some((c) => c.metodo === 'DELETE')).toBe(false);

    await userEvent.click(within(dialogo).getByRole('button', { name: 'Excluir' }));

    expect(await screen.findByRole('status')).toHaveTextContent('"Caneta" foi excluído.');
    await waitFor(() => expect(screen.queryByRole('cell', { name: 'Caneta' })).not.toBeInTheDocument());
  });

  it('cancelar a confirmação não exclui', async () => {
    const { chamadas } = simularAPI({ 'GET /api/modulo/exemplos': { status: 200, corpo: [CANETA] } });
    montar();

    await userEvent.click(await screen.findByRole('button', { name: 'Excluir Caneta' }));
    await userEvent.click(screen.getByRole('button', { name: 'Cancelar' }));

    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
    expect(chamadas.filter((c) => c.metodo === 'DELETE')).toHaveLength(0);
  });
});
