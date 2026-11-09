---
name: treinamento-front
description: >-
  Regras do front-end do Treinamento (`Front/App`): React 19 + TypeScript estrito + Vite, React Router 7
  (modo data, rotas `lazy`), TanStack Query para dado do servidor, CSS Modules + design tokens, ícones
  lucide. Cobre a estrutura de pastas (`app/`, `core/`, `modulos/`, `paginas/`), o cliente HTTP único e o
  tratamento de erro (ProblemDetails, erros por campo), o MENU SANFONA dirigido pelo back (`GET /api/menu`),
  o padrão de CRUD (lista + formulário + exclusão com confirmação), acessibilidade (WCAG 2.2 AA, WAI-ARIA),
  testes com Vitest + Testing Library e o checklist de validação (build, lint, teste). Use sempre que o
  trabalho tocar `Front/`, um `.tsx`/`.ts`/`.css`, uma tela, formulário, tabela, menu, rota, chamada à API,
  estilo ou teste de front — inclusive pedido em português ("criar tela", "ajustar o menu", "o botão não
  responde", "nova página", "formulário") e mesmo quando o pedido não diz "front".
---

# Front do Treinamento

SPA única em **`Front/App`**. Dev: `npm run dev` (porta **3010**, proxy de `/api` para o Launcher em **6010**).

## 1. Estrutura

```
src/
  app/          composição: rotas (rotas.tsx), cliente do TanStack Query
  core/         "framework" básica da casa — genérica, sem nome de módulo
    api/        cliente.ts (fetch único), ApiErro.ts
    layout/     Casca (barra + menu lateral + <Outlet/>)
    menu/       MenuSanfona, useMenu, useSecoesAbertas, catálogo de ícones
    ui/         Aviso, Campo, Carregando, Confirmar
    formatacao.ts
  modulos/<modulo>/<recurso>/   telas por recurso: tipos.ts, api.ts (hooks), *Pagina.tsx
  paginas/      páginas da casca (Painel, Sobre, NaoEncontrada, ErroDeRota)
  estilos/      tokens.css (variáveis) e global.css (classes utilitárias)
  test/         setup do Vitest
```

`core/` não importa de `modulos/`. Um módulo não importa de outro módulo.

## 2. Regras binárias

- **TypeScript estrito** (`strict`, `noUncheckedIndexedAccess`). Proibido `any`, `as unknown as`, `@ts-ignore`.
  `import type` para tipo (o lint cobra).
- **Dado do servidor é do TanStack Query** — nunca `useEffect` + `fetch` + `useState`. Chaves por **fábrica**
  (`chavesExemplo.lista()`); mutação **invalida** as chaves afetadas no `onSuccess`.
- **HTTP só pelo `core/api/cliente.ts`** (`api.get/post/put/delete`). `fetch` solto é defeito.
- **Erro mudo é defeito.** Toda falha diz o que e por quê; sem texto do servidor, nomeia método, rota e status.
  "Ocorreu um erro" é proibido.
- **Validação é do back.** O 422 traz TODOS os erros por campo (`ApiErro.camposComErro`); o formulário marca
  cada campo (`<Campo erro=…>`) e mostra o resumo no `<Aviso>`. Recusa de negócio = `aviso` (laranja); falha
  técnica = `erro`.
- **Opções de lookup vêm do back** (`GET /api/modulo/situacoes`), nunca cravadas no front.
- **O menu vem do back** (`Back/Launcher/Menu/MenuEstatico.cs`, `GET /api/menu`). O front não tem lista de menu.
  Item novo: entra no `MenuEstatico` com a `Rota`, e a rota entra em `app/rotas.tsx`. Ícone novo: entra no
  catálogo `core/menu/icones.ts` (import nomeado — preserva o tree-shaking).
- **Estilo**: cor, espaço e medida só por variável de `estilos/tokens.css`. Componente com estilo próprio usa
  CSS Module (`X.module.css`); classe utilitária comum fica em `global.css`. Nada de estilo inline para layout.
- **Texto em português**, escrito direto no componente. Sem i18n.
- **Um componente por arquivo**, nome do arquivo = nome do componente. Página termina em `Pagina`.
- Efeito não chama `setState` de forma síncrona (regra `react-hooks/set-state-in-effect`): derive no render ou
  reaja no evento.

## 3. Menu sanfona (`core/menu/MenuSanfona.tsx`)

Padrão WAI-ARIA *Accordion*: cabeçalho = `<button aria-expanded aria-controls>` dentro de `<h2>`; painel =
`role="region"` com `aria-labelledby`; seção fechada é `inert` (Tab não entra). Teclado: Enter/Espaço alterna,
↑/↓ andam entre cabeçalhos, Home/End vão às pontas. Várias seções podem ficar abertas; o estado é lembrado em
`localStorage`; a seção da rota atual abre sozinha; item ativo recebe `aria-current="page"` (via `NavLink`).
Animação por `grid-template-rows` (0fr→1fr), desligada em `prefers-reduced-motion`. Em tela ≤ 768px o menu vira
gaveta (botão na barra, Esc fecha, véu clicável).

## 3-bis. Relatório (download de arquivo) — modelo: `modulos/relatorios/exemplos/`

- Arquivo vem por **`api.baixar(rota, nomePadrao)`** (nunca `fetch` solto): devolve `{ conteudo: Blob, nomeArquivo }`,
  com o nome lido do `Content-Disposition` (`filename*` primeiro, para acento). Erro segue o padrão (422 por campo).
- Entregar ao usuário com **`salvarArquivo(arquivo)`** (`core/arquivo/`): Blob → link temporário → clique → libera.
- Gerar é **`useMutation`** (cada clique é uma emissão nova), não `useQuery`.
- URL só com os filtros preenchidos (`rotaDoRelatorio`). Opções de filtro vêm do back.
- Um botão por formato, cada um com `aria-describedby` dizendo o que o formato entrega; sucesso em `role="status"`
  com o nome do arquivo.
- Teste: `arquivo(nome, tipo)` do `apiFalsa` simula a resposta; espionar `HTMLAnchorElement.prototype.click`.

## 4. CRUD padrão (modelo: `modulos/modulo/exemplo/`)

| Arquivo | Papel |
|---|---|
| `tipos.ts` | espelho dos DTOs do back (camelCase) |
| `api.ts` | fábrica de chaves + hooks `useX`, `useXs`, `useGravarX(id?)`, `useExcluirX` |
| `XsPagina.tsx` | lista: busca, tabela (`<caption>`, `scope`), editar (link), excluir (`<Confirmar>`), estados vazio/carga/erro |
| `XFormPagina.tsx` | inclusão (`/novo`) e edição (`/:id`) no mesmo componente; `key` remonta ao trocar de registro |

Rotas de módulo entram **`lazy`** em `app/rotas.tsx`.

## 5. Acessibilidade (WCAG 2.2 AA — binária)

Contraste de texto ≥ 4.5:1 e de não-texto ≥ 3:1; estado nunca só por cor; foco sempre visível
(`:focus-visible`); todo campo com `<label>` ligado (o `<Campo>` faz); botão só-ícone com `aria-label`;
mensagem de erro com `role="alert"`; link "Pular para o conteúdo" na casca; diálogo pelo `<dialog>` nativo.

## 6. Validação antes de relatar

```powershell
cd Front/App; npm run build; npm run lint; npm test -- <arquivo do que mudou>
```

Teste com Vitest + Testing Library, consultando por **papel e nome acessível** (`getByRole('button', { name })`),
nunca por classe CSS. Componente novo de `core/` nasce com teste.
