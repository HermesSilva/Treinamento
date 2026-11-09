# Treinamento — diretivas do projeto

> Este arquivo é o **núcleo** que molda toda interação: o que é o projeto, a stack, como validar e as
> regras de operação. O conhecimento detalhado vive em **skills** (`.claude/skills/`), carregadas sob
> demanda — em conflito, **a skill manda**:
> - **`treinamento-back`** → arquitetura de módulo, nomenclatura, CRUD passo a passo, erros, migração.
> - **`treinamento-dase`** → o MER e o MCP do DASE, templates de geração (EF Core padrão).
> - **`treinamento-front`** → React, menu sanfona, CRUD de tela, acessibilidade.
> - **`treinamento-testes`** → os 4 projetos de teste (unit e integração no back, Vitest e Playwright no front).

## 1. O que é

Projeto de treinamento com os padrões do TootegaERP, **sem a framework Tootega**: EF Core padrão no back,
React com uma "framework" básica própria (`Front/App/src/core`) no front.

| Camada | Stack |
|---|---|
| Back | .NET 10, ASP.NET Core (controllers MVC), EF Core 10, MySQL 8 (provedor oficial `MySql.EntityFrameworkCore`) |
| Modelo de dados | DASE (`Back/MER-Modulo.dsorm`) → código gerado por `.DASE/Templates/csharp-efcore` |
| Front | React 19, TypeScript estrito, Vite, React Router 7, TanStack Query, CSS Modules, lucide |
| Testes de back | xUnit v3 — `Modulo.Test.Unit` (SQLite em memória) e `Modulo.Test.Integration` (WebApplicationFactory + SQLite em memória) |
| Testes de front | Vitest + Testing Library (`Front/App`) e Playwright E2E (`Front/Tests`) |

```
Treinamento.slnx            solução (raiz); Launcher na raiz da solução, módulo na pasta /Modulo/
global.json                 SDK .NET
.DASE/                      templates, catálogo de tipos e spec do MCP do DASE
.claude/                    skills e configuração do assistente
Back/                       Launcher + Modulo.{Common,Service,Infra,API} + Modulo.Test.{Unit,Integration} + MER-Modulo.dsorm
                            + Treinamento.Core (biblioteca transversal; Relatorios/ = motor de PDF/CSV) + Treinamento.Core.Test.Unit
Front/App/                  SPA (+ testes Vitest ao lado do código)
Front/Tests/                E2E Playwright
```

Portas de desenvolvimento: back **6010** (`Back/Launcher`), front **3010** (proxy de `/api` para o back).
Banco: MySQL em `localhost:3306`, base `casali` (usuário `root`), migrada no boot do Launcher. A conexão de
desenvolvimento fica em `Back/Launcher/appsettings.Development.json`; o `appsettings.json` não tem credencial.

## 2. Regras de engenharia — resumo (texto completo nas skills)

- **O MER vem primeiro.** Toda mudança de dados entra no `.dsorm` **pelo MCP do DASE** — nunca à mão — e o
  código é **regerado**. Arquivo gerado (`*.Design.cs`, `Configurations/`, `Lookups/`) não se edita.
- **Módulo = 4 projetos** `Common` ← `Service` ← `Infra` ← `API`; host `Launcher`. Service não conhece EF nem
  HTTP; a entidade do EF nunca sai da Infra (fronteira = DTO).
- **Endpoint é controller MVC** com rota no atributo. Nada de Minimal API.
- **Documentação da API = OpenAPI nativo + Scalar** (`/openapi/v1.json`, `/scalar`, só com
  `DocumentacaoAPI:Habilitada`). **Swagger/Swashbuckle é proibido.**
- **Nomenclatura**: tabela `MODx<Nome>`, PK `<Tabela>ID`, FK = nome da PK de destino; **siglas maiúsculas**;
  parâmetro `p…`; um tipo por arquivo.
- **Enumerado ⇒ tabela-lookup + FK** (PK Int16, coluna `Valor` = descrição em português). O front recebe as
  opções do back.
- **Validação completa no back**: todos os erros de uma vez, por campo (422); o front marca cada campo.
- **Erro mudo é defeito** — no back e no front. Toda falha diz o que aconteceu e por quê; "ocorreu um erro" é bug.
- **O menu vem do back** (`Back/Launcher/Menu/MenuEstatico.cs` → `GET /api/menu`); o front só o renderiza.
- **Acessibilidade WCAG 2.2 AA** no front; texto em **português**, sem i18n.
- **Versões de pacote** só em `Back/Directory.Packages.props` (back) e `Front/App/package.json` (front).

## 3. Como o assistente deve operar

- **Responder em português**, com ortografia correta. Identificadores técnicos no original.
- **Tudo é UTF-8** (sem BOM). Script grava com codificação explícita.
- **Shell**: PowerShell 7 é o padrão; Git Bash só quando a tarefa exige POSIX — e a sintaxe nunca se mistura.
- **Validar com fato antes de afirmar**: build que compilou, arquivo lido, teste que rodou. Não sabe ⇒ diz e apura.
- **Validação de rotina = compilar**:
  - back: `dotnet build Treinamento.slnx` com **0 erros e 0 avisos**;
  - front: `npm run build` e `npm run lint` em `Front/App`.
  Teste roda **só o relacionado ao que mudou** (`npm test -- <arquivo>`, `dotnet test --project <proj> --filter-class <classe>`), ou quando o
  dono pedir. **E2E só a pedido** (ele usa o MySQL real) ou quando a tarefa é de teste. Mudou código de produção ⇒
  escrever o teste que a mudança exige, na camada mais barata que a prova (skill `treinamento-testes`).
- **Subir back ou front (`dotnet run`, `npm run dev`) só quando o dono PEDIR**, e em segundo plano, informando os
  endereços; **nunca por iniciativa própria**, nem "para conferir" uma tela. Derrubar processo para destravar build,
  pode, avisando. (O README ensina o aluno a pedir isso por prompt.)
- **Planejar antes de fazer** coisa nova/estrutural; coisa miúda já combinada, faz.
- **Não assumir**: decisão do dono que falta ⇒ pergunta (`AskUserQuestion`, recomendação em primeiro, uma
  pendência por vez).
- **Nunca commitar nem empurrar sem pedido explícito.** Nunca criar ou trocar de branch.
- **Não quebrar o passado**: divergiu do que existe ⇒ estudar, ajustar o existente, depois seguir.
- **Explicação para o aluno vai no `README.md`** (binária). O projeto é de treinamento: o que se explica ao dono
  sobre o projeto (o que é uma peça, por que existe, como usar) vai para o README, escrito para quem está
  começando em C#/.NET e IA — a resposta no chat não é o lugar onde a explicação fica.
- **No README, exemplo de "como fazer" é um PROMPT para a IA** (binária), não uma lista de passos manuais
  (arquivo a criar, comando a digitar). O aluno aprende a descrever o que quer e a revisar; o *como* está nas
  skills. Junto do prompt, explicar por que ele funciona e o que conferir no resultado.
