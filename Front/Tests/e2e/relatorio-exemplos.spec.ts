import { readFile } from 'node:fs/promises';

import { expect, test } from '@playwright/test';

/** O relatório pelo menu, baixando de verdade os dois formatos contra o MySQL. */
test.describe('relatório de exemplos por situação', () => {
  test('abre pelo menu e baixa o PDF', async ({ page }) => {
    await page.goto('/');
    await page.getByRole('button', { name: 'Relatórios' }).click();
    await page.getByRole('link', { name: 'Exemplos por situação' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Exemplos por situação' })).toBeVisible();

    const download = page.waitForEvent('download');
    await page.getByRole('button', { name: 'Gerar PDF' }).click();
    const arquivo = await download;

    expect(arquivo.suggestedFilename()).toMatch(/^relatorio-exemplos-por-situacao-\d{8}-\d{6}\.pdf$/);
    const conteudo = await readFile(await arquivo.path());
    expect(conteudo.subarray(0, 5).toString('latin1')).toBe('%PDF-');
    await expect(page.getByRole('status')).toContainText(arquivo.suggestedFilename());
  });

  test('baixa o CSV linear, com BOM e cabeçalho', async ({ page }) => {
    await page.goto('/relatorios/exemplos');

    const download = page.waitForEvent('download');
    await page.getByRole('button', { name: 'Gerar CSV' }).click();
    const arquivo = await download;

    expect(arquivo.suggestedFilename()).toMatch(/\.csv$/);
    const conteudo = await readFile(await arquivo.path());
    expect([...conteudo.subarray(0, 3)]).toEqual([0xef, 0xbb, 0xbf]);
    expect(conteudo.subarray(3).toString('utf8').split('\r\n')[0]).toBe('Situação;Nome;Criado em;Preço');
  });

  test('filtro inválido é recusado sem baixar nada', async ({ page }) => {
    await page.goto('/relatorios/exemplos');
    await page.getByRole('textbox', { name: 'Nome contém' }).evaluate((campo: HTMLInputElement) => campo.removeAttribute('maxlength'));
    await page.getByRole('textbox', { name: 'Nome contém' }).fill('x'.repeat(121));

    await page.getByRole('button', { name: 'Gerar PDF' }).click();

    await expect(page.getByRole('alert')).toContainText('O relatório não foi gerado');
    await expect(page.getByRole('textbox', { name: 'Nome contém' })).toHaveAttribute('aria-invalid', 'true');
  });
});
