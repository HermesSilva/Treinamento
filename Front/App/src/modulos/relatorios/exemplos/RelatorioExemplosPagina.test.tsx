import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';

import { RelatorioExemplosPagina } from './RelatorioExemplosPagina';
import { rotaDoRelatorio } from './api';
import { arquivo, problemaDeValidacao, simularAPI } from '@/test/apiFalsa';
import { renderizarTela } from '@/test/renderizar';

const SITUACOES = { status: 200, corpo: [{ id: 1, descricao: 'Ativo' }, { id: 2, descricao: 'Inativo' }] };

function montar() {
  return renderizarTela(<RelatorioExemplosPagina />, { caminho: '/relatorios/exemplos', padrao: '/relatorios/exemplos' });
}

/** O jsdom não baixa arquivo: espiona a criação do endereço temporário e o clique no link. */
function espionarDownload() {
  const criar = vi.fn(() => 'blob:falso');
  vi.stubGlobal('URL', Object.assign(URL, { createObjectURL: criar, revokeObjectURL: vi.fn() }));
  const clique = vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => {});
  return { criar, clique };
}

describe('rotaDoRelatorio', () => {
  it('leva só os filtros preenchidos', () => {
    expect(rotaDoRelatorio('pdf', { situacao: '', nome: '  ' })).toBe('/modulo/relatorios/exemplos/pdf');
    expect(rotaDoRelatorio('csv', { situacao: '2', nome: ' cane ' })).toBe('/modulo/relatorios/exemplos/csv?situacao=2&nome=cane');
  });
});

describe('RelatorioExemplosPagina', () => {
  it('gera o CSV com os filtros escolhidos e avisa o nome do arquivo', async () => {
    const { chamadas } = simularAPI({
      'GET /api/modulo/situacoes': SITUACOES,
      'GET /api/modulo/relatorios/exemplos/csv?situacao=1&nome=cane': arquivo('relatorio-exemplos.csv', 'text/csv'),
    });
    const { clique } = espionarDownload();
    montar();

    await screen.findByRole('option', { name: 'Ativo' }); // as opções vêm do back: espera chegarem
    await userEvent.selectOptions(screen.getByRole('combobox', { name: 'Situação' }), 'Ativo');
    await userEvent.type(screen.getByRole('textbox', { name: 'Nome contém' }), 'cane');
    await userEvent.click(screen.getByRole('button', { name: 'Gerar CSV' }));

    expect(await screen.findByRole('status')).toHaveTextContent('Arquivo "relatorio-exemplos.csv" gerado.');
    expect(clique).toHaveBeenCalledOnce();
    expect(chamadas.map((c) => c.url)).toContain('/api/modulo/relatorios/exemplos/csv?situacao=1&nome=cane');
  });

  it('gera o PDF sem filtro', async () => {
    simularAPI({
      'GET /api/modulo/situacoes': SITUACOES,
      'GET /api/modulo/relatorios/exemplos/pdf': arquivo('relatorio-exemplos.pdf', 'application/pdf'),
    });
    espionarDownload();
    montar();

    await userEvent.click(await screen.findByRole('button', { name: 'Gerar PDF' }));

    expect(await screen.findByRole('status')).toHaveTextContent('relatorio-exemplos.pdf');
  });

  it('recusa do back marca o filtro e não baixa nada', async () => {
    simularAPI({
      'GET /api/modulo/situacoes': SITUACOES,
      'GET /api/modulo/relatorios/exemplos/pdf?nome=x': problemaDeValidacao('O relatório não foi gerado: corrija os filtros marcados.', {
        Nome: ['O trecho do nome tem 121 caracteres; o limite é 120.'],
      }),
    });
    const { clique } = espionarDownload();
    montar();

    await userEvent.type(await screen.findByRole('textbox', { name: 'Nome contém' }), 'x');
    await userEvent.click(screen.getByRole('button', { name: 'Gerar PDF' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('O relatório não foi gerado');
    expect(screen.getByRole('textbox', { name: 'Nome contém' })).toHaveAttribute('aria-invalid', 'true');
    expect(clique).not.toHaveBeenCalled();
  });

  it('cada botão diz o que o formato entrega', async () => {
    simularAPI({ 'GET /api/modulo/situacoes': SITUACOES });
    montar();

    expect(await screen.findByRole('button', { name: 'Gerar PDF' })).toHaveAccessibleDescription(/quebra por situação, subtotal/);
    expect(screen.getByRole('button', { name: 'Gerar CSV' })).toHaveAccessibleDescription(/uma linha por exemplo/);
  });
});
