---
name: treinamento-testes
description: >-
  Testes do Treinamento — back e front. Cobre os quatro projetos de teste e o papel de cada um:
  `Back/Modulo.Test.Unit` (xUnit v3; serviço contra repositório FALSO, repositório e DbContext em SQLite
  em memória, migração do MySQL em dia com o modelo), `Back/Modulo.Test.Integration` (WebApplicationFactory
  com o MySQL trocado por SQLite em memória, pipeline HTTP stateful), `Front/App` (Vitest + Testing Library,
  `fetch` simulado) e `Front/Tests` (Playwright E2E contra a pilha inteira, MySQL real). Inclui os
  utilitários (`RepositorioExemploFalso`, `BancoSQLiteMemoria`, `FabricaAPI`, `simularAPI`, `renderizarTela`),
  as convenções de nome, o que cada camada prova e o que NÃO prova, quando rodar o quê e os comandos exatos
  (o `dotnet test` do .NET 10 usa o Microsoft Testing Platform). Use sempre que o trabalho for escrever,
  corrigir, rodar ou revisar teste — inclusive pedido em português ("criar teste", "testar o CRUD", "rodar os
  testes", "teste quebrou", "cobertura", "E2E", "teste de integração").
---

# Testes do Treinamento

## 1. Os quatro projetos

| Projeto | Ferramenta | Prova | Não prova |
|---|---|---|---|
| `Back/Modulo.Test.Unit` | xUnit v3 | regra do serviço (repositório **falso**); repositório e DbContext em **SQLite em memória** (consulta traduzível, auditoria, `Restrict`, seed da lookup); **migração do MySQL em dia** com o modelo (`MigracoesTestes`) | MySQL real, HTTP |
| `Back/Modulo.Test.Integration` | xUnit v3 + `WebApplicationFactory<Program>` | a aplicação inteira com **SQLite em memória** no lugar do MySQL: rotas, códigos HTTP, formato do erro (422/404), OpenAPI/Scalar, menu | tela; MySQL real |
| `Front/App` (`*.test.ts(x)` ao lado do código) | Vitest + Testing Library | componente e tela com `fetch` **simulado**: renderização, acessibilidade, erro por campo, confirmação | contrato real do back |
| `Front/Tests` | Playwright | o usuário no navegador contra back + front + **MySQL real** (base `casali_e2e`): menu sanfona (desktop e celular), CRUD ponta a ponta | — |

**Regra de ouro:** cada coisa se prova na camada MAIS BARATA que a alcança. Regra de negócio → unitário do
serviço. Consulta EF → unitário do repositório. Migração em dia → `MigracoesTestes`. Contrato HTTP →
integração. Comportamento de tela → Vitest. Banco real e caminho crítico do usuário → E2E.

## 2. Back

**Projeto de teste herda tudo** de `Back/Directory.Build.props` (nome termina em `.Test.Unit`/`.Test.Integration`
⇒ `IsTestProject`, `OutputType=Exe`) e `Directory.Build.targets` (xUnit v3, runner, Test SDK, coverlet,
`using Xunit`). O `.csproj` declara só referências e pacotes próprios. Versões em `Directory.Packages.props`.

- **Nome**: classe `<Alvo>Testes`; método `Acao_Condicao_Resultado` (`Incluir_NomeRepetido_RecusaNoCampoNome`).
- **Cancelamento**: `TestContext.Current.CancellationToken` em toda chamada assíncrona.
- **Asserção**: `Assert` do xUnit — sem biblioteca extra. Mensagem de erro do produto se confere pelo
  conteúdo que importa (o ID, o nome), não pela frase inteira.
- **Falso escrito à mão** (`Falsos/`), sem biblioteca de mock: o comportamento fica legível no teste.
- **SQLite em memória** (`Infra/BancoSQLiteMemoria`): um banco por teste, `EnsureCreated`, `NovoContexto()`
  a cada passo — ler em contexto novo prova que o dado chegou ao banco.
- **Migração em dia** (`Infra/MigracoesTestes`): monta o modelo com `UseMySQL` **sem conectar** e exige
  `HasPendingModelChanges() == false`. Mudou o MER, regerou e esqueceu o `migrations add` ⇒ falha aqui. É o
  único teste que olha as migrações, já que unitário e integração usam SQLite.
- **Integração** (`Infra/FabricaAPI`, *assembly fixture*): o host inteiro, com o registro do DbContext MySQL
  **trocado** por SQLite em memória — `ConfigureTestServices` remove `DbContextOptions<MODxDBContext>` e
  `IDbContextOptionsConfiguration<MODxDBContext>` e registra o SQLite. Schema por `EnsureCreated` (as migrações
  são do MySQL), `Banco:MigrarNoBoot=false`. **O MySQL não precisa estar no ar.**
  - UMA conexão aberta serve o host inteiro (o banco em memória vive enquanto ela vive) ⇒ **sem paralelismo**
    entre classes (`xunit.runner.json`: `parallelizeTestCollections: false`).
  - O banco é compartilhado pelos testes ⇒ cada teste cria seu dado com **nome único** e nunca conta com banco
    vazio. `BancoEmMemoriaTestes` garante que a corrida não caiu no MySQL de desenvolvimento.
- Teste de integração é **pipeline stateful**: incluir → listar → editar → recusar → excluir, cada passo sobre
  o estado do anterior.
- Dado de teste **nunca** na base `casali` de desenvolvimento nem dentro do repositório.

## 3. Front

- Teste **ao lado** do código (`X.test.tsx`). Consulta por **papel e nome acessível**
  (`getByRole('button', { name })`, `toHaveAccessibleDescription`) — nunca por classe CSS ou `data-testid`
  quando há papel. Se não dá para achar pelo papel, o componente tem defeito de acessibilidade.
- `simularAPI({ 'GET /api/rota': { status, corpo } })` (`src/test/apiFalsa.ts`) troca o `fetch`; rota não
  registrada **falha** o teste. Resposta pode ser função (estado que muda entre chamadas). `problemaDeValidacao`
  monta o 422 do ASP.NET.
- `renderizarTela(<Tela/>, { caminho, padrao, rotas })` (`src/test/renderizar.tsx`) monta com TanStack Query
  (cliente novo, sem retentativa) e roteador em memória; `rotas` extras provam a navegação.
- Interação por `userEvent` (não `fireEvent`). O `setup.ts` limpa DOM, `localStorage` e mocks a cada teste e
  completa o `<dialog>` que o jsdom não implementa.
- **E2E** (`Front/Tests/e2e`): `playwright.config.ts` **reusa** back e front se já estão no ar; se não, sobe os
  dois (back na base MySQL `casali_e2e`, separada da `casali` de desenvolvimento — criada pela migração no boot)
  e derruba no fim. Spec de CRUD é `serial` e usa nome único por corrida. Menu roda também no projeto `celular`.

## 4. Quando rodar e comandos

Rodar **só o relacionado ao que mudou**; E2E **só a pedido do dono** ou quando a tarefa é de teste.

O .NET 10 roda testes pelo **Microsoft Testing Platform** (`global.json` → `"test": { "runner": ... }`): a
sintaxe é `--project`/`--solution`, e o filtro do xUnit v3 é `--filter-class`/`--filter-method`.

```powershell
# back — tudo
dotnet test --solution Treinamento.slnx
# back — unitário, só uma classe
dotnet test --project Back/Modulo.Test.Unit --filter-class "Modulo.Test.Unit.Service.ServicoExemploTestes"
# back — integração (SQLite em memória; não precisa do MySQL)
dotnet test --project Back/Modulo.Test.Integration
# front — unitário (um arquivo)
cd Front/App; npm test -- src/modulos/modulo/exemplo/ExemplosPagina.test.tsx
# front — E2E (precisa do MySQL; primeira vez: npm install; npm run instalar-navegadores)
cd Front/Tests; npm test
```

⚠️ **Launcher no ar trava `Back/Launcher/bin`** e o build da integração (que referencia o Launcher) falha com
`MSB3026 ... being used by another process`. Sem derrubar o processo, compile para outra pasta e rode o
executável do xUnit v3:

```powershell
dotnet build Back/Modulo.Test.Integration -o $env:TEMP\treinamento-testes\integration
& "$env:TEMP\treinamento-testes\integration\Modulo.Test.Integration.exe"
```
