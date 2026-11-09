import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import fs from 'node:fs';
import path from 'node:path';

// VERSÃO DO BUILD — fonte única: Back/Launcher/Version.props (a mesma que carimba o back).
// No CI, BUILD_VERSION (lida do mesmo arquivo) tem precedência.
function versaoDoBuild(): string {
  const doAmbiente = process.env.BUILD_VERSION?.trim();
  if (doAmbiente)
    return doAmbiente;

  try {
    const props = fs.readFileSync(path.resolve(import.meta.dirname, '../../Back/Launcher/Version.props'), 'utf8');
    const campo = (pNome: string) => props.match(new RegExp(`<${pNome}>(\\d+)</${pNome}>`))?.[1];
    const partes = ['MajorVersion', 'MinorVersion', 'PatchVersion', 'BuildNumber'].map(campo);
    return partes.every(Boolean) ? partes.join('.') : 'dev';
  } catch {
    return 'dev';
  }
}

// Back (Launcher) em desenvolvimento: Back/Launcher/Properties/launchSettings.json.
const BACK = process.env.VITE_BACK_URL ?? 'http://localhost:6010';

export default defineConfig({
  plugins: [react()],
  define: {
    __VERSAO__: JSON.stringify(versaoDoBuild()),
  },
  resolve: {
    alias: {
      '@': path.resolve(import.meta.dirname, './src'),
    },
  },
  server: {
    port: 3010,
    strictPort: true,
    proxy: {
      '/api': { target: BACK, changeOrigin: true, secure: false },
    },
  },
  build: {
    sourcemap: true,
    rollupOptions: {
      output: {
        // Dependências estáveis em chunks próprios: o navegador as reaproveita entre deploys.
        manualChunks(pID: string) {
          if (!pID.includes('node_modules'))
            return undefined;
          if (/[\\/](react|react-dom|scheduler|react-router)[\\/]/.test(pID))
            return 'vendor-react';
          if (pID.includes('@tanstack'))
            return 'vendor-query';
          if (pID.includes('lucide-react'))
            return 'vendor-icones';
          return 'vendor';
        },
      },
    },
  },
});
