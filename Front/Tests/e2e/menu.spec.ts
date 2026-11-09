import { expect, test } from '@playwright/test';

/** O menu sanfona, montado com o que o back devolve em /api/menu. */
test.describe('menu sanfona', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
  });

  test('mostra as seções que o back declara', async ({ page, request, isMobile }) => {
    const grupos = (await (await request.get('/api/menu')).json()) as { titulo: string }[];
    if (isMobile)
      await page.getByRole('button', { name: 'Abrir menu' }).click();

    const menu = page.getByRole('navigation', { name: 'Menu principal' });
    for (const grupo of grupos)
      await expect(menu.getByRole('button', { name: grupo.titulo })).toBeVisible();
  });

  test('abre a seção, navega pelo item e lembra a seção aberta ao recarregar', async ({ page, isMobile }) => {
    if (isMobile)
      await page.getByRole('button', { name: 'Abrir menu' }).click();

    const secao = page.getByRole('button', { name: 'Módulo' });
    await secao.click();
    await expect(secao).toHaveAttribute('aria-expanded', 'true');

    await page.getByRole('link', { name: 'Exemplos', exact: true }).click();
    await expect(page).toHaveURL(/\/modulo\/exemplos$/);
    await expect(page.getByRole('heading', { level: 1, name: 'Exemplos' })).toBeVisible();

    await page.reload();
    if (isMobile)
      await page.getByRole('button', { name: 'Abrir menu' }).click();
    await expect(page.getByRole('link', { name: 'Exemplos', exact: true })).toHaveAttribute('aria-current', 'page');
  });

  test('é operável só pelo teclado', async ({ page, isMobile }) => {
    test.skip(isMobile, 'teclado físico é cenário de desktop');

    await page.getByRole('button', { name: 'Início' }).focus();
    await page.keyboard.press('ArrowDown');
    await expect(page.getByRole('button', { name: 'Módulo' })).toBeFocused();
    await page.keyboard.press('Enter');
    await expect(page.getByRole('button', { name: 'Módulo' })).toHaveAttribute('aria-expanded', 'true');
    await page.keyboard.press('End');
    await expect(page.getByRole('button', { name: 'Sistema' })).toBeFocused();
  });

  test('no celular vira gaveta que fecha ao navegar', async ({ page, isMobile }) => {
    test.skip(!isMobile, 'gaveta só existe em tela estreita');

    const abrir = page.getByRole('button', { name: 'Abrir menu' });
    await abrir.click();
    await page.getByRole('button', { name: 'Sistema' }).click();
    await page.getByRole('link', { name: 'Sobre' }).click();

    await expect(page.getByRole('heading', { level: 1, name: 'Sobre' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Abrir menu' })).toHaveAttribute('aria-expanded', 'false');
  });
});
