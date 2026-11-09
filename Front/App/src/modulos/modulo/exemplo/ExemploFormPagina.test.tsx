import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';

import { ExemploFormPagina } from './ExemploFormPagina';
import { problemaDeValidacao, simularAPI } from '@/test/apiFalsa';
import { renderizarTela } from '@/test/renderizar';

const SITUACOES = { status: 200, corpo: [{ id: 1, descricao: 'Ativo' }, { id: 2, descricao: 'Inativo' }] };

function montar(pCaminho: string) {
  return renderizarTela(<ExemploFormPagina />, {
    caminho: pCaminho,
    padrao: pCaminho.endsWith('/novo') ? '/modulo/exemplos/novo' : '/modulo/exemplos/:id',
    rotas: [{ path: '/modulo/exemplos', element: <h1>Lista de exemplos</h1> }],
  });
}

describe('ExemploFormPagina', () => {
  it('inclui e volta à lista', async () => {
    const { chamadas } = simularAPI({
      'GET /api/modulo/situacoes': SITUACOES,
      'POST /api/modulo/exemplos': { status: 201, corpo: { id: 'novo' } },
    });
    montar('/modulo/exemplos/novo');

    await userEvent.type(screen.getByRole('textbox', { name: /Nome/ }), 'Caneta');
    await userEvent.type(screen.getByRole('spinbutton', { name: /Preço/ }), '3.5');
    await userEvent.selectOptions(await screen.findByRole('combobox', { name: /Situação/ }), 'Inativo');
    await userEvent.click(screen.getByRole('button', { name: 'Gravar' }));

    expect(await screen.findByRole('heading', { name: 'Lista de exemplos' })).toBeInTheDocument();
    expect(chamadas.find((c) => c.metodo === 'POST')?.corpo).toEqual({ nome: 'Caneta', preco: 3.5, situacao: 2 });
  });

  it('recusa do back marca CADA campo recusado e mostra o resumo como aviso', async () => {
    simularAPI({
      'GET /api/modulo/situacoes': SITUACOES,
      'POST /api/modulo/exemplos': problemaDeValidacao('O exemplo não foi gravado: corrija os campos marcados.', {
        Nome: ['Informe o nome.'],
        Preco: ['O preço não pode ser negativo.'],
      }),
    });
    montar('/modulo/exemplos/novo');

    await userEvent.click(screen.getByRole('button', { name: 'Gravar' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('O exemplo não foi gravado');
    expect(screen.getByRole('textbox', { name: /Nome/ })).toHaveAttribute('aria-invalid', 'true');
    expect(screen.getByRole('textbox', { name: /Nome/ })).toHaveAccessibleDescription('Informe o nome.');
    expect(screen.getByRole('spinbutton', { name: /Preço/ })).toHaveAccessibleDescription('O preço não pode ser negativo.');
    expect(screen.getByRole('combobox', { name: /Situação/ })).not.toHaveAttribute('aria-invalid');
  });

  it('edição carrega o registro e grava por PUT', async () => {
    const { chamadas } = simularAPI({
      'GET /api/modulo/situacoes': SITUACOES,
      'GET /api/modulo/exemplos/a1': { status: 200, corpo: { id: 'a1', nome: 'Caneta', preco: 3.5, situacao: 1, situacaoDescricao: 'Ativo' } },
      'PUT /api/modulo/exemplos/a1': { status: 204 },
    });
    montar('/modulo/exemplos/a1');

    const nome = await screen.findByRole('textbox', { name: /Nome/ });
    expect(screen.getByRole('heading', { name: 'Editar exemplo' })).toBeInTheDocument();
    expect(nome).toHaveValue('Caneta');

    await userEvent.clear(nome);
    await userEvent.type(nome, 'Caneta azul');
    await userEvent.click(screen.getByRole('button', { name: 'Gravar' }));

    await screen.findByRole('heading', { name: 'Lista de exemplos' });
    expect(chamadas.find((c) => c.metodo === 'PUT')?.corpo).toEqual({ nome: 'Caneta azul', preco: 3.5, situacao: 1 });
  });

  it('registro inexistente explica e oferece voltar', async () => {
    simularAPI({
      'GET /api/modulo/situacoes': SITUACOES,
      'GET /api/modulo/exemplos/zz': { status: 404, corpo: { title: 'O exemplo zz não foi encontrado: ele pode ter sido excluído.' } },
    });
    montar('/modulo/exemplos/zz');

    expect(await screen.findByRole('alert')).toHaveTextContent('O exemplo zz não foi encontrado');
    expect(screen.getByRole('link', { name: 'Voltar à lista' })).toBeInTheDocument();
  });
});
