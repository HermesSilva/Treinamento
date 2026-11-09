import { defineConfig, devices } from '@playwright/test';
import path from 'node:path';

/**
 * Testes E2E: navegador real contra a pilha inteira (Launcher + Vite + MySQL).
 *
 * Se back e front já estão no ar, são REUSADOS; se não, o Playwright os sobe e os derruba no fim.
 * Em CI (`CI=true`) sempre sobe os próprios. O back usa a base `casali_e2e`, separada da de
 * desenvolvimento, para o teste não sujar nem depender do dado do dia a dia.
 */
const RAIZ = path.resolve(import.meta.dirname, '../..');
const FRONT = 'http://localhost:3010';
const BACK = 'http://localhost:6010';
const NO_CI = Boolean(process.env.CI);

export default defineConfig({
  testDir: './e2e',
  outputDir: './test-results',
  fullyParallel: false,
  workers: 1,
  forbidOnly: NO_CI,
  retries: NO_CI ? 1 : 0,
  timeout: 30_000,
  expect: { timeout: 7_000 },
  reporter: [['list'], ['html', { outputFolder: 'playwright-report', open: 'never' }]],

  use: {
    baseURL: FRONT,
    locale: 'pt-BR',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },

  projects: [
    { name: 'desktop', use: { ...devices['Desktop Chrome'] } },
    { name: 'celular', use: { ...devices['Pixel 7'] }, testMatch: /menu\.spec\.ts/ },
  ],

  webServer: [
    {
      command: 'dotnet run --project Back/Launcher --no-launch-profile',
      cwd: RAIZ,
      url: `${BACK}/api/saude`,
      reuseExistingServer: !NO_CI,
      timeout: 180_000,
      env: {
        ASPNETCORE_ENVIRONMENT: 'Development',
        ASPNETCORE_URLS: BACK,
        ConnectionStrings__DefaultConnection:
          'server=localhost;port=3306;database=casali_e2e;user=root;password=senhas',
      },
    },
    {
      command: 'npm run dev',
      cwd: path.join(RAIZ, 'Front/App'),
      url: FRONT,
      reuseExistingServer: !NO_CI,
      timeout: 120_000,
    },
  ],
});
