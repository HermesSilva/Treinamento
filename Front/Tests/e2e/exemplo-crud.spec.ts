import { expect, test, type Page } from '@playwright/test';

/**
 * CRUD de Exemplo de ponta a ponta, como o usuário faz: um PIPELINE em que cada passo parte do estado
 * deixado pelo anterior. Nome único por corrida — a base E2E é compartilhada entre corridas.
 */
test.describe.configure({ mode: 'serial' });

const nome = `Caneta E2E ${Date.now()}`;

async function abrirLista(pPagina: Page) {
  await pPagina.goto('/modulo/exemplos');
  await expect(pPagina.getByRole('heading', { level: 1, name: 'Exemplos' })).toBeVisible();
}

function linhaDe(pPagina: Page, pNome: string) {
  return pPagina.getByRole('row').filter({ has: pPagina.getByRole('cell', { name: pNome, exact: true }) });
}

test('recusa do back marca todos os campos de uma vez', async ({ page }) => {
  await page.goto('/modulo/exemplos/novo');
  await page.getByRole('spinbutton', { name: /Preço/ }).fill('-1');
  await page.getByRole('button', { name: 'Gravar' }).click();

  await expect(page.getByRole('alert')).toContainText('não foi gravado');
  await expect(page.getByRole('textbox', { name: /Nome/ })).toHaveAttribute('aria-invalid', 'true');
  await expect(page.getByRole('spinbutton', { name: /Preço/ })).toHaveAttribute('aria-invalid', 'true');
});

test('inclui um exemplo e o encontra na lista', async ({ page }) => {
  await abrirLista(page);
  await page.getByRole('link', { name: 'Novo exemplo' }).click();

  await page.getByRole('textbox', { name: /Nome/ }).fill(nome);
  await page.getByRole('spinbutton', { name: /Preço/ }).fill('3.50');
  await page.getByRole('combobox', { name: /Situação/ }).selectOption({ label: 'Ativo' });
  await page.getByRole('button', { name: 'Gravar' }).click();

  await expect(page).toHaveURL(/\/modulo\/exemplos$/);
  await page.getByRole('searchbox', { name: 'Buscar pelo nome' }).fill(nome);
  const linha = linhaDe(page, nome);
  await expect(linha).toContainText('R$');
  await expect(linha).toContainText('3,50');
  await expect(linha).toContainText('Ativo');
});

test('não aceita outro exemplo com o mesmo nome', async ({ page }) => {
  await page.goto('/modulo/exemplos/novo');
  await page.getByRole('textbox', { name: /Nome/ }).fill(nome);
  await page.getByRole('button', { name: 'Gravar' }).click();

  await expect(page.getByRole('textbox', { name: /Nome/ })).toHaveAttribute('aria-invalid', 'true');
  await expect(page.getByText(/Já existe um exemplo chamado/)).toBeVisible();
});

test('edita o exemplo', async ({ page }) => {
  await abrirLista(page);
  await page.getByRole('link', { name: `Editar ${nome}` }).click();

  await expect(page.getByRole('heading', { level: 1, name: 'Editar exemplo' })).toBeVisible();
  await expect(page.getByRole('textbox', { name: /Nome/ })).toHaveValue(nome);
  await page.getByRole('spinbutton', { name: /Preço/ }).fill('7.25');
  await page.getByRole('combobox', { name: /Situação/ }).selectOption({ label: 'Inativo' });
  await page.getByRole('button', { name: 'Gravar' }).click();

  await page.getByRole('searchbox', { name: 'Buscar pelo nome' }).fill(nome);
  await expect(linhaDe(page, nome)).toContainText('7,25');
  await expect(linhaDe(page, nome)).toContainText('Inativo');
});

test('exclui o exemplo depois de confirmar', async ({ page }) => {
  await abrirLista(page);
  await page.getByRole('button', { name: `Excluir ${nome}` }).click();

  const dialogo = page.getByRole('dialog', { name: 'Excluir exemplo' });
  await expect(dialogo).toContainText(nome);
  await dialogo.getByRole('button', { name: 'Excluir' }).click();

  await expect(page.getByRole('status')).toContainText(`"${nome}" foi excluído.`);
  await expect(linhaDe(page, nome)).toHaveCount(0);
});
