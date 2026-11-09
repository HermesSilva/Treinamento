# Treinamento

Projeto-base para aprender a construir um sistema web completo em **C# / .NET** (back-end) e **React**
(front-end), com o **modelo de dados desenhado numa ferramenta visual (DASE)** e com **Inteligência
Artificial (Claude Code)** como parceira de desenvolvimento.

> ### ⚠️ Antes de tudo: esta é UMA forma de fazer, não A forma
>
> Tudo o que está aqui — a divisão em camadas, os nomes, as bibliotecas, as regras — é **uma** maneira
> organizada e coerente de construir software. Ela foi escolhida porque funciona bem para o tipo de sistema
> que fazemos (cadastros, regras de negócio, telas de manutenção) e porque é parecida com a do TootegaERP,
> o sistema de verdade de onde estes padrões vieram.
>
> **Não é a única maneira correta.** Em outros projetos e empresas você vai encontrar arquiteturas
> diferentes (Clean Architecture, Vertical Slices, CQRS, MediatR, Minimal APIs, Angular, Vue…), e muitas
> delas são excelentes. O objetivo aqui não é decorar regras, e sim entender **por que** cada decisão foi
> tomada. Quem entende o porquê consegue avaliar quando uma regra vale e quando outra seria melhor.
>
> Ao longo deste documento, cada padrão vem com três partes: **o que é**, **por que usamos** e **o que mais
> existe**.

---

## Sumário

1. [O que este projeto tem](#1-o-que-este-projeto-tem)
2. [Pré-requisitos: o que instalar no computador](#2-pré-requisitos-o-que-instalar-no-computador)
3. [Ferramentas do VS Code (DASE, DASE MCP, Cockpit)](#3-ferramentas-do-vs-code)
4. [Primeiros passos: rodando o projeto](#4-primeiros-passos-rodando-o-projeto)
5. [Tour pelas pastas](#5-tour-pelas-pastas)
6. [Como uma requisição atravessa o sistema](#6-como-uma-requisição-atravessa-o-sistema)
7. [Padrões e boas práticas — e por que foram escolhidos](#7-padrões-e-boas-práticas--e-por-que-foram-escolhidos)
8. [Trabalhando com IA (Claude Code)](#8-trabalhando-com-ia-claude-code)
9. [Pedindo à IA: uma tabela nova com CRUD completo](#9-pedindo-à-ia-uma-tabela-nova-com-crud-completo)
10. [Testes](#10-testes)
11. [Problemas comuns](#11-problemas-comuns)
12. [Glossário](#12-glossário)

---

## 1. O que este projeto tem

| Parte | Tecnologia | Em uma frase |
|---|---|---|
| Back-end | .NET 10, ASP.NET Core, Entity Framework Core 10 | a API que recebe pedidos, aplica as regras e grava no banco |
| Banco | **MySQL 8** | o banco de dados relacional open source mais usado do mundo; aqui roda na sua máquina, em `localhost` |
| Modelo de dados | **DASE** (`Back/MER-Modulo.dsorm`) | o desenho das tabelas, de onde o código das entidades é **gerado** |
| Front-end | React 19, TypeScript, Vite | as telas que o usuário vê no navegador |
| Documentação da API | OpenAPI + **Scalar** | uma página para ver e testar a API sem escrever código |
| Testes | xUnit v3, Vitest, Playwright | código que confere se o sistema faz o que deveria |
| IA | **Claude Code** + skills + MCPs | um assistente que conhece as regras do projeto e opera as ferramentas |

Já vem pronto um exemplo completo para você estudar e copiar: a tabela **Exemplo**, com cadastro, lista,
edição e exclusão; um **menu sanfona** montado com dados do back; uma **function** e uma **procedure** no banco;
um **relatório em PDF e CSV** gerado por um motor próprio; e testes em todas as camadas.

---

## 2. Pré-requisitos: o que instalar no computador

| Software | Para quê |
|---|---|
| **.NET SDK 10** (10.0.4xx) | compilar e rodar o back-end. O SDK traz o compilador C#, o `dotnet` e as bibliotecas |
| **dotnet-ef** | ferramenta do Entity Framework usada para criar **migrações** |
| **MySQL Server 8** | o banco de dados. No Windows, o *MySQL Installer* instala o servidor como serviço e, se quiser, o **MySQL Workbench** para ver as tabelas. Este projeto espera usuário `root` com senha `senhas` em `localhost:3306` |
| **Node.js 22+** | rodar as ferramentas do front (Vite, testes, lint). O `npm` vem junto |
| **VS Code** | o editor. É nele que rodam o DASE e o Cockpit |
| **Claude Code (CLI)** | o assistente de IA. O Cockpit e os MCPs conversam com ele |
| **Git** | controle de versão |

Instale o VS Code, o Claude Code e o Cockpit primeiro: com eles prontos, a própria IA confere o resto.

```text
Confira se este computador tem tudo o que a seção 2 do README pede: a versão do .NET SDK do global.json,
o dotnet-ef, o Node.js, o Git e o MySQL rodando em localhost:3306 aceitando root/senhas.
Me mostre uma tabela com o que está ok e o que falta, e como resolver cada pendência.
```

```text
Instale (ou atualize) o dotnet-ef na versão compatível com o EF Core deste projeto.
```

**Por que pedir à IA, e não conferir na mão:** ela sabe qual versão o projeto exige (lê o `global.json` e o
`Directory.Packages.props`) e compara com o que está instalado. Assim você não precisa saber de antemão cada
comando de verificação, e aprende vendo os que ela usa.

> 💡 **Por que a versão do SDK está "travada"?** O arquivo `global.json`, na raiz, diz qual versão do .NET
> SDK o projeto usa. Assim todo mundo compila com a mesma versão, e "na minha máquina funciona" deixa de
> ser problema.

---

## 3. Ferramentas do VS Code

Ao abrir a pasta do projeto, o VS Code oferece instalar as extensões recomendadas (lista em
`.vscode/extensions.json`). Aceite. Abaixo está o que cada uma faz e por que ela está aqui.

### 3.1 Primeiro, o que é um MCP?

**MCP** (*Model Context Protocol*) é um padrão aberto que permite a um assistente de IA **usar ferramentas
de verdade**: ler um modelo de dados, executar uma consulta SQL, abrir um arquivo de um jeito controlado.

Sem MCP, a IA só consegue **ler e escrever texto**. Para mexer no modelo de dados, por exemplo, ela teria de
editar o arquivo `.dsorm` na mão, um XML cheio de IDs internos que é fácil de corromper. Com o MCP do DASE,
ela chama operações como "adicionar tabela" e "adicionar campo", e **quem altera o arquivo é a própria
ferramenta**, que sabe manter tudo coerente.

Pense no MCP como um **conjunto de botões** que a ferramenta oferece à IA: cada botão faz uma coisa bem
definida e segura.

### 3.2 DASE — Design-Aided Software Engineering

**Extensão:** `hermessilva.dase` · **Arquivo que ela abre:** `*.dsorm`

**O que é:** um editor **visual** de modelo de dados (MER/ORM) dentro do VS Code. Você desenha tabelas,
campos, chaves e relacionamentos como num diagrama, e o DASE **gera o código C#** das entidades e
configurações do Entity Framework.

**O que ele sabe fazer:** criar e abrir modelos, adicionar tabelas e campos, validar o modelo, gerar o código
C#, exportar o diagrama como imagem (SVG), importar e exportar DBML e gerar script SQL. Neste projeto você **pede
à IA**, que opera o DASE pelo MCP (seção 3.3), e acompanha o resultado no diagrama:

```text
Abra o MER do módulo, me descreva as tabelas que existem e como elas se ligam.
```

```text
Exporte o MER-Modulo em DBML e me explique o que cada tabela guarda.
```

**Qual o ganho:**

- **Uma fonte da verdade.** O desenho do banco fica num lugar só (`Back/MER-Modulo.dsorm`). Entidade,
  configuração e `DbSet` são gerados a partir dele, e não há risco de "o código diz uma coisa e o banco
  outra".
- **Menos código repetitivo.** Cada tabela gera de 2 a 3 arquivos que você não precisa digitar nem revisar
  linha a linha.
- **Padrão garantido.** Os templates (`.DASE/Templates/csharp-efcore`) aplicam as mesmas regras em todas as
  tabelas: nomes, tamanhos, chaves, auditoria.
- **Documentação viva.** O diagrama é a melhor explicação do banco para quem chega ao projeto.

**Configuração importante:** `dase.agentBridge.enabled` precisa estar **ligada** para o DASE MCP funcionar
(é a "ponte" entre o editor e a IA).

### 3.3 DASE MCP — o DASE operado pela IA

**Extensão:** `hermessilva.dase-mcp`

**O que é:** um servidor MCP que dá à IA cerca de 40 ferramentas para **ler e editar o modelo `.dsorm` aberto
no DASE**: listar tabelas, criar tabela, adicionar campo, criar relacionamento, gravar dados iniciais (seed),
validar, salvar e gerar o código. A especificação completa de cada ferramenta está em
`.DASE/MCP_API_SPEC.md`.

**Como ativar (uma vez só, no VS Code):** com o DASE aberto, execute o comando **"DASE ORM Designer MCP:
Register with Claude Code CLI"** pela paleta (Ctrl+Shift+P). Esse passo é seu porque é ele que dá à IA acesso
ao DASE. Depois, a conferência é com ela:

```text
Verifique se o MCP do DASE está conectado, em qual workspace ele está e qual modelo .dsorm está aberto.
```

**Qual o ganho:**

- Você pode pedir em português: *"crie a tabela Cliente com Nome (120) e CPF (11), ligada à Situação"*. A IA
  executa a sequência correta de operações no DASE, valida, gera o código e cria a migração.
- **Segurança:** a IA nunca edita o XML do `.dsorm` diretamente. O `.claude/settings.json` deste projeto
  **proíbe** isso. Toda mudança passa pela ferramenta, que mantém o arquivo íntegro.
- **Você vê acontecer:** as tabelas aparecem no diagrama em tempo real, e dá para conferir e corrigir ali
  mesmo.

> ⚠️ O MCP do DASE trabalha no **workspace aberto no VS Code**. Se o VS Code estiver com outro projeto
> aberto, a IA vai mexer no modelo desse outro projeto. Confira antes.

### 3.4 Tootega Cockpit — uma interface completa para o Claude Code

**Extensão:** `hermessilva.tootega-cockpit`

**O que é:** uma interface gráfica, dentro do VS Code, para o **Claude Code CLI**. Ela **não substitui** o CLI:
toda a inteligência (agente, ferramentas, skills, MCPs, permissões) continua lá. O Cockpit **mostra e
controla** o que acontece.

**O que você vê nele:**

- **Linha do tempo:** cada ação da IA (ler arquivo, buscar, editar, rodar comando) vira um cartão, com o que
  foi feito, em qual arquivo e qual foi o resultado.
- **Diferenças (diff) antes de aprovar:** quando a IA quer alterar um arquivo, você vê lado a lado o antes e o
  depois e aprova ou recusa.
- **Custo, cache e limites da conta** em tempo real.
- **Modo de planejamento** e **checkpoints**, para voltar a um ponto anterior se algo der errado.
- Interface em **português** e correção de acentuação na saída do PowerShell.

**Qual o ganho, especialmente para quem está aprendendo:**

- **Transparência.** Você acompanha o raciocínio e cada passo da IA, e isso é aprendizado: dá para ver
  *como* um desenvolvedor experiente investigaria o problema.
- **Controle.** Nada é alterado sem você ver. Aprender a **revisar** o que a IA propõe é uma das habilidades
  mais importantes no desenvolvimento com IA.
- **Histórico.** As sessões ficam registradas para você revisitar depois.

### 3.5 Outras extensões recomendadas

| Extensão | Para quê |
|---|---|
| **C# Dev Kit** (`ms-dotnettools.csdevkit`) | IntelliSense, depuração e o gerenciador de solução do .NET |
| **ESLint** (`dbaeumer.vscode-eslint`) | mostra no editor os problemas que o `npm run lint` acusaria |
| **Vitest** (`vitest.explorer`) | roda e depura os testes do front pelo painel de testes |
| **Playwright** (`ms-playwright.playwright`) | roda os testes E2E vendo o navegador; grava interações para gerar teste |

---

## 4. Primeiros passos: rodando o projeto

```text
Suba o back e o front em segundo plano. Antes, instale as dependências do front se faltarem.
Quando os dois estiverem no ar, me diga os endereços e confirme que o back aplicou as migrações no MySQL.
```

O que a IA vai fazer, para você entender o que aparece na tela:

- **Back-end** (`Back/Launcher`), em **http://localhost:6010**. Ao iniciar, ele aplica as migrações na base
  `casali` do MySQL, criando ou atualizando as tabelas.
- **Front-end** (`Front/App`), em **http://localhost:3010**. Na primeira vez, o `npm install` baixa as
  dependências; depois, o Vite serve as telas.

Com os dois no ar, abra **http://localhost:3010** no navegador. Para ver e testar a API, abra
**http://localhost:6010/scalar**.

```text
Derrube o back e o front que estão rodando.
```

> ⚠️ A IA **só sobe a aplicação quando você pede**. Por iniciativa própria ela não faz isso, nem "para conferir"
> (regra do `CLAUDE.md`), porque processo esquecido rodando trava o build e ocupa as portas.

> 💡 **Por que duas portas?** O back (6010) e o front (3010) são programas separados. Em desenvolvimento, o
> Vite (servidor do front) **repassa** tudo o que começa com `/api` para o back. Assim o navegador acha que
> fala com um servidor só, e evitamos problemas de CORS. Por isso o Scalar (`/scalar`) só abre na porta do
> back.

---

## 5. Tour pelas pastas

```
Treinamento/
├── Treinamento.slnx            ← a SOLUÇÃO: lista os projetos C#. Abra no VS Code ou Visual Studio
├── global.json                 ← fixa a versão do .NET SDK
├── CLAUDE.md                   ← as regras do projeto que a IA lê em toda conversa
├── .claude/                    ← configuração da IA: skills (conhecimento) e permissões
├── .DASE/                      ← templates de geração de código e catálogo de tipos do DASE
├── .vscode/                    ← extensões recomendadas
├── Back/
│   ├── Directory.Build.props   ← configurações comuns a TODOS os projetos C#
│   ├── Directory.Packages.props← versões de TODOS os pacotes NuGet, num lugar só
│   ├── MER-Modulo.dsorm        ← o modelo de dados (abre no DASE)
│   ├── Launcher/               ← o programa que "liga" tudo (o host)
│   ├── Modulo.Common/          ← vocabulário: DTOs, interfaces, enums, exceções
│   ├── Modulo.Service/         ← regras de negócio
│   ├── Modulo.Infra/           ← banco de dados (Entity Framework)
│   ├── Modulo.API/             ← controllers (a porta HTTP)
│   ├── Modulo.Test.Unit/       ← testes unitários
│   ├── Modulo.Test.Integration/← testes de integração
│   ├── Treinamento.Core/       ← biblioteca transversal; em Relatorios/, o motor de PDF e CSV
│   └── Treinamento.Core.Test.Unit/ ← testes do Core (em Relatorios/, os do motor)
└── Front/
    ├── App/                    ← a aplicação React (+ testes unitários ao lado do código)
    └── Tests/                  ← testes E2E (navegador de verdade)
```

---

## 6. Como uma requisição atravessa o sistema

Acompanhe o que acontece quando o usuário clica em **Gravar** na tela de novo exemplo:

```
 Navegador                    Back-end
 ─────────                    ───────────────────────────────────────────────────────────────
 ExemploFormPagina.tsx
   └─ useGravarExemplo  ──POST /api/modulo/exemplos──►  ExemploController        (Modulo.API)
        (TanStack Query)       { nome, preco, situacao }   └─ ServicoExemplo     (Modulo.Service)
                                                                ├─ valida TUDO
                                                                └─ IRepositorioExemplo (porta, Modulo.Common)
                                                                     └─ RepositorioExemplo (Modulo.Infra)
                                                                          └─ MODxDBContext → MySQL
   ◄── 201 Created  ou  422 com a lista de erros por campo ──┘
```

1. A **tela** junta os dados do formulário e chama a API pelo **cliente HTTP único**
   (`src/core/api/cliente.ts`).
2. O **controller** só traduz HTTP: recebe o JSON e chama o serviço.
3. O **serviço** aplica as regras (nome obrigatório, sem repetição, preço não negativo…). Se algo falhar, junta
   **todos** os erros e lança uma `NegocioExcecao`.
4. Se estiver tudo certo, o serviço pede ao **repositório** que grave. O repositório usa o **Entity Framework**,
   que gera o SQL.
5. O `SaveChanges` do **DbContext** preenche sozinho as colunas de auditoria (quem criou, quando).
6. Se houve erro de regra, um **filtro** transforma a exceção em resposta **422** com os erros de cada campo,
   e a tela marca cada campo em vermelho.

---

## 7. Padrões e boas práticas — e por que foram escolhidos

> Lembrete: cada item é **uma escolha**, com vantagens e custos. Os "por quês" mostram o raciocínio; as
> "alternativas" mostram que existem outros caminhos válidos.

### 7.1 Arquitetura do back-end: módulo em 4 projetos

**O que é:** cada módulo de negócio é dividido em quatro projetos C#, e cada um só pode depender dos que vêm
antes:

```
Common  ←  Service  ←  Infra  ←  API  ←  Launcher
```

| Projeto | Contém | Não pode conhecer |
|---|---|---|
| **Common** | DTOs, interfaces ("portas"), enums das lookups, exceções | nada (nem EF, nem ASP.NET) |
| **Service** | regras de negócio | EF Core e HTTP |
| **Infra** | DbContext, entidades, repositórios, migrações | controllers |
| **API** | controllers e a montagem do módulo (`InjecaoModulo`) | — |

**Por que usamos:**

- **A regra de negócio fica isolada.** O `ServicoExemplo` não sabe se o dado vem do MySQL, de um
  arquivo ou de uma lista em memória: ele conversa com a interface `IRepositorioExemplo`. Por isso dá para
  **testá-lo sem banco nenhum** (veja `RepositorioExemploFalso`), o que é rápido e confiável.
- **O compilador vigia a arquitetura.** Como o Service não referencia o projeto do EF, é **impossível**
  escrever uma consulta ao banco dentro de uma regra de negócio. O erro aparece na compilação, não numa revisão.
- **Trocar uma peça não derruba as outras.** Mudar de banco afeta só a Infra; trocar a API afeta só a API.

**Alternativas:** *Clean Architecture* (parecida, com mais camadas), *Vertical Slices* (organiza por
funcionalidade em vez de por camada), ou um **projeto único** com pastas, que é perfeitamente aceitável em
sistemas pequenos. Quatro projetos têm um custo de cerimônia, que compensa quando o sistema cresce.

### 7.2 DTO na fronteira: a entidade do banco nunca sai da Infra

**O que é:** o que trafega entre a API e o front é um **DTO** (`ExemploDTO`, `ExemploGravacaoDTO`), um
`record` simples, e nunca a entidade do EF (`MODxExemplo`).

**Por que:** a entidade tem colunas que o usuário não deve ver nem alterar (auditoria) e pode ter navegações
que geram consultas inesperadas. O DTO é um **contrato** explícito: mudar o banco não muda a API sem você
perceber, e o front não consegue enviar um campo que não deveria (ataque de *over-posting*).

**Alternativa:** expor a entidade direto é comum em protótipos. É mais rápido, mas acopla o front ao banco.

### 7.3 Repositório com projeção direta no DTO

**O que é:** o repositório lê com `AsNoTracking()` e **projeta** o resultado direto no DTO
(`select new ExemploDTO(...)`), filtrando e ordenando **antes** da projeção.

**Por que:**

- `AsNoTracking()` diz ao EF "só vou ler, não precisa vigiar mudanças", o que é mais rápido e gasta menos
  memória.
- A projeção faz o SQL buscar **só as colunas necessárias**.
- Filtrar **antes** de projetar é obrigatório: depois de virar `record`, o EF não consegue traduzir o
  `Where` para SQL. Esse defeito existiu neste projeto e **foi o teste unitário que o encontrou**. É um bom
  exemplo de por que testes valem a pena.

**Alternativa:** muitos projetos usam o `DbContext` direto no serviço, sem repositório. O próprio
`DbContext` já é um "repositório", e essa é uma escolha legítima. Aqui o repositório existe para manter o
Service livre do EF (7.1).

### 7.4 Controllers MVC (e não Minimal APIs)

**O que é:** cada recurso tem um controller (`ExemploController`) com a rota declarada no atributo
(`[Route("api/modulo/exemplos")]`). O host só chama `MapControllers()`.

**Por que:** organização previsível (um arquivo por recurso, no projeto do módulo), filtros aplicados de forma
global (como o tratamento de erros) e o controller fica **magro**, só traduzindo HTTP.

**Alternativa:** *Minimal APIs* (`app.MapGet(...)`) são mais enxutas e ótimas para serviços pequenos. Em
sistemas com dezenas de recursos, tendem a virar um arquivo enorme se não houver disciplina.

### 7.5 Validação completa no back, com todos os erros de uma vez

**O que é:** o serviço confere **todos** os campos e devolve **todos** os erros juntos (HTTP 422, formato
`ValidationProblemDetails`). A tela marca cada campo com sua mensagem.

**Por que:** é frustrante corrigir um campo, gravar e só então descobrir o próximo erro. E a validação **tem**
de estar no back: o front pode ser contornado (qualquer um pode chamar a API direto). Validar também no front
é bônus de usabilidade, nunca substituto.

**Alternativa:** bibliotecas como **FluentValidation** organizam validações em classes próprias e são muito
usadas. Aqui a validação é escrita à mão no serviço para ficar visível e didática.

### 7.6 Erros e mensagens: "erro mudo é defeito"

**O que é:** toda mensagem de erro diz **o que** aconteceu e **por quê**, e quando possível **o que fazer**.
"Ocorreu um erro" é proibido. Erro de negócio vira 422 (aviso laranja), registro inexistente vira 404, e o
front, sem texto do servidor, mostra método, rota e status.

**Por que:** uma mensagem genérica não ajuda o usuário e esconde a causa de quem vai consertar. Exemplo do
projeto: *"Já existe um exemplo chamado "Caneta". Use outro nome para não confundir os dois."*

### 7.7 Modelo de dados primeiro (DASE) e código gerado

**O que é:** toda mudança de dados (tabela, campo, chave, índice) começa no **MER**, pelo DASE. Só depois o
código é **gerado** e a **migração** é criada. Arquivos gerados (`*.Design.cs`, `Configurations/`, `Lookups/`)
**não se editam**; comportamento extra vai num arquivo `partial` com o mesmo nome, sem `.Design`.

**Por que:** uma fonte única elimina divergência entre banco, código e documentação. Gerar código elimina erro
de digitação e garante o padrão.

**Sobre os templates:** os templates vieram do TootegaERP, que usa uma framework própria. Aqui eles foram
**refatorados para EF Core puro**: nenhuma dependência além da Microsoft. Os tipos de coluna viraram
chamadas padrão (`.HasMaxLength(120)`, `.HasPrecision(18, 2)`), e as classes-base de auditoria e de lookup
passaram a ser geradas dentro do próprio módulo.

**Alternativas:** *Code-First* puro (escrever as classes à mão e deixar o EF criar o banco) é o caminho mais
comum na comunidade .NET; *Database-First* (gerar o código a partir de um banco existente) também existe.

### 7.8 Enumerados como tabela-lookup

**O que é:** valores fixos como "Ativo/Inativo" viram uma **tabela** (`MODxSituacao`) com chave numérica e
descrição, mais um **enum** C# gerado com os mesmos valores. A coluna da outra tabela é uma **chave
estrangeira** para ela.

**Por que:** o banco passa a **garantir** que só existam valores válidos; relatórios e consultas SQL mostram a
descrição sem depender do código; e o front recebe as opções pela API (`/api/modulo/situacoes`) em vez de
repetir a lista. O seed da tabela sai do enum, então os dois nunca divergem.

**Alternativa:** gravar o enum como número ou texto numa coluna simples. É mais fácil, mas o banco deixa de
proteger o dado.

### 7.9 Auditoria automática e exclusão sem cascata

**O que é:** toda entidade herda `MODxEntidadeAuditavel` (quem criou, quando, quem alterou, quando). O
`SaveChanges` preenche essas colunas sozinho. E toda chave estrangeira é `Restrict`: o banco **recusa** apagar
um registro que outro usa.

**Por que:** auditoria preenchida "na mão" um dia é esquecida, e no `SaveChanges` ela não depende de
lembrança. Exclusão em cascata pode apagar centenas de registros sem querer; com `Restrict`, quem quiser
apagar dados ligados precisa fazer isso de forma consciente, por regra de negócio.

### 7.10 Nomenclatura e organização do código

| Regra | Exemplo | Por quê |
|---|---|---|
| Prefixo do módulo nas tabelas | `MODxExemplo` | em um banco com vários módulos, o nome diz de quem é a tabela |
| PK = nome da tabela + `ID` | `MODxExemploID` | a chave estrangeira tem o mesmo nome em todas as tabelas, e um JOIN se lê sozinho |
| Siglas em maiúsculas | `ID`, `DTO`, `API`, `HTTP` | consistência: nunca `Id` num lugar e `ID` em outro |
| Parâmetros com `p` | `pID`, `pDados` | dentro do método, fica claro o que veio de fora |
| Um tipo por arquivo | `ServicoExemplo.cs` | encontrar o código pelo nome do arquivo |
| Código em português | `ServicoExemplo`, `Incluir` | o domínio é brasileiro; nomes em português evitam traduções ruins |

**Alternativa:** a convenção oficial da Microsoft usa `Id`, não usa prefixo `p` e é em inglês. Ambas
funcionam. O importante é **escolher uma e ser consistente**.

### 7.11 Configuração centralizada do build

**O que é:** `Directory.Build.props` (propriedades comuns), `Directory.Build.targets` (pacotes comuns de
teste) e `Directory.Packages.props` (versão de cada pacote, num lugar só: *Central Package Management*).

**Por que:** atualizar o EF Core é mudar **uma linha**; projeto novo herda tudo sem copiar configuração. Um
pacote com falha de segurança vindo de outro pacote (transitivo) também se corrige ali, como foi feito com o
`System.Security.Cryptography.Pkcs`.

### 7.12 Banco MySQL com o provedor oficial — e SQLite em memória nos testes

**O que é:** o sistema grava no **MySQL 8** (base `casali`), usando o provedor **oficial da Oracle**,
`MySql.EntityFrameworkCore`. Nos testes automáticos do back, o MySQL é **trocado** por um **SQLite em memória**:
um banco que nasce vazio na memória RAM, dura só enquanto o teste roda e some no fim.

**Por que esse provedor:** existe outro provedor para MySQL, o **Pomelo**, muito popular, mas ele parou no EF
Core 9 e **não tem versão para o EF Core 10**, que é o que usamos. Ao escolher uma biblioteca, confira sempre
se ela acompanha a versão da sua plataforma. Esse é o tipo de detalhe que faz um projeto "não compilar do nada".

**Por que SQLite em memória nos testes:**

- **Velocidade:** criar e destruir um banco em memória leva milissegundos.
- **Independência:** os testes rodam em qualquer máquina, sem precisar do MySQL instalado ou ligado, e nunca
  sujam a base `casali` de desenvolvimento.
- **Isolamento:** cada corrida começa do zero, e não sobra nada depois.

**O custo dessa escolha (e como foi coberto):** SQLite não é MySQL. Ele não confere tamanho de coluna, compara
texto de outro jeito e ignora as migrações, que são escritas para o MySQL. Por isso existem duas redes de
proteção:

- o teste `MigracoesTestes` monta o modelo **com o provedor MySQL**, sem conectar, e falha se alguém mudou o
  modelo e esqueceu de criar a migração;
- o teste **E2E** (`Front/Tests`) roda contra o **MySQL de verdade**, na base `casali_e2e`.

**Credencial:** a conexão de desenvolvimento fica em `Back/Launcher/appsettings.Development.json`. O
`appsettings.json` principal fica **sem senha** de propósito; em outros ambientes ela vem de uma variável de
ambiente (`ConnectionStrings__DefaultConnection`). Senha de servidor real **nunca** vai para o Git.

**Alternativas:** *Testcontainers*, que sobe um MySQL de verdade em Docker para cada corrida de testes, é a
opção mais fiel e é muito usada, mas exige Docker. Também existe o provedor *InMemory* do EF, que não é banco
relacional e por isso é desaconselhado pela própria Microsoft para testes.

### 7.13 Rotinas no banco (function e procedure), controladas pelo EF

Às vezes faz sentido o **banco** executar uma parte do trabalho: um cálculo usado em muitas consultas, ou uma
consulta pesada que fica melhor perto dos dados. O MySQL tem dois tipos de rotina para isso:

| Tipo | Recebe | Devolve | Onde se usa |
|---|---|---|---|
| **FUNCTION** | parâmetros | **um valor** | dentro de um `SELECT`, como qualquer função (`ROUND`, `CONCAT`…) |
| **PROCEDURE** | parâmetros | **uma lista de linhas** (ou nada) | sozinha, com `CALL` |

O projeto traz um exemplo de cada:

| Rotina | Recebe | Devolve |
|---|---|---|
| `MODxFN_PrecoComDesconto` | preço e percentual de desconto | o preço com desconto, arredondado em 2 casas |
| `MODxSP_ListarExemplosPorSituacao` | a situação (Ativo/Inativo) | a lista de exemplos nessa situação, em ordem de nome |

O ponto principal: **quem usa não percebe que existe SQL do outro lado.** Para o resto do código são métodos
comuns do `MODxDBContext`.

#### 7.13.1 Onde cada peça fica

```
Back/Modulo.Infra/
├── Persistencia/
│   ├── Rotinas/
│   │   ├── MODxFN_PrecoComDesconto.v1.sql            ← o SQL da function (versão 1)
│   │   ├── MODxSP_ListarExemplosPorSituacao.v1.sql   ← o SQL da procedure (versão 1)
│   │   ├── RotinasSQL.cs                             ← lê os .sql embutidos na DLL
│   │   ├── ExemploPorSituacaoLinha.cs                ← o formato de cada linha que a procedure devolve
│   │   └── ExemploComDescontoLinha.cs                ← o formato do resultado da function no LINQ
│   └── MODxDBContext.Rotinas.cs                      ← os MÉTODOS que o resto do código chama
└── Migrations/
    └── ..._CriarRotinasExemplo.cs                    ← a migração que CRIA (Up) e REMOVE (Down) as rotinas
```

#### 7.13.2 Criar e alterar: sempre por migração

As tabelas nascem por migração; as rotinas também. Assim **toda base**, a sua, a do colega ou a de produção,
recebe as rotinas **na mesma ordem e na mesma versão**, sem ninguém rodar script à mão.

**1. O SQL fica num arquivo `.sql` com versão no nome** (`MODxFN_PrecoComDesconto.v1.sql`). O arquivo é
**embutido na DLL** da Infra (`<EmbeddedResource>` no `Modulo.Infra.csproj`) e lido por `RotinasSQL.Ler(...)`.
Por que arquivo separado: o SQL fica legível, com realce de cores, e pode ser testado num cliente MySQL.

**2. A migração aplica o SQL.** O `dotnet ef migrations add` gera a migração **vazia**, porque o EF não enxerga
rotinas no modelo, e o conteúdo é escrito à mão:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.Sql("DROP FUNCTION IF EXISTS MODxFN_PrecoComDesconto;");
    migrationBuilder.Sql(RotinasSQL.Ler("MODxFN_PrecoComDesconto.v1"));
    // … o mesmo para a procedure
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.Sql("DROP PROCEDURE IF EXISTS MODxSP_ListarExemplosPorSituacao;");
    migrationBuilder.Sql("DROP FUNCTION IF EXISTS MODxFN_PrecoComDesconto;");
}
```

- O **`Up`** cria; o **`Down`** desfaz exatamente o que o `Up` fez. Isso permite **voltar** a migração.
- O `DROP … IF EXISTS` antes do `CREATE` deixa o passo seguro mesmo se a rotina já existir.

**3. Por que a versão no nome do arquivo é obrigatória.** Uma migração é uma **foto do passado** e não pode mudar
depois de aplicada. Se ela lesse "o arquivo da function", sem versão, alterar a function mudaria também o que a
migração antiga cria, e uma base nova sairia diferente de uma base que evoluiu passo a passo. Com a versão no
nome, **cada migração aponta para um arquivo que nunca mais muda**.

**4. Alterar uma rotina** é criar a **v2** e uma migração nova que troca uma pela outra:

- `MODxFN_PrecoComDesconto.v2.sql`, com o novo corpo. A v1 fica intacta.
- Migração nova: o `Up` remove a função e cria a partir da **v2**; o `Down` remove e recria a partir da **v1**.

**5. Uma exigência do MySQL.** Com o *binary log* ligado (padrão do MySQL 8), o servidor recusa `CREATE
FUNCTION` que não declare se mexe em dados (erro 1418). Por isso a function declara `DETERMINISTIC` (mesma
entrada, mesma saída) e `NO SQL` (não lê nem grava tabelas). A procedure declara `READS SQL DATA`.

**6. Erro que explica.** Percentual fora de 0 a 100 faz a function recusar com `SIGNAL`, e a mensagem chega
inteira ao C#: *"O percentual de desconto deve estar entre 0 e 100; foi informado 150.00."*

#### 7.13.3 Chamar: métodos comuns do `MODxDBContext`

Tudo está em `MODxDBContext.Rotinas.cs`. São três formas de uso:

**a) A function, avulsa: um valor.**

```csharp
decimal preco = await contexto.CalcularPrecoComDescontoAsync(100m, 10m);   // 90.00
```

Por dentro, é `Database.SqlQuery<decimal>($"SELECT MODxFN_PrecoComDesconto({pPreco}, {pPercentual}) AS Value")`.
Os valores entre chaves **viram parâmetros SQL**, nunca texto colado na consulta: é isso que impede *SQL
injection*. A coluna se chama `Value` porque é o nome que o EF espera quando o resultado é um tipo simples.

**b) A function dentro de uma consulta LINQ: um valor por linha.**

```csharp
var lista = await contexto.MODxExemplo
    .Select(e => new { e.Nome, e.Preco, ComDesconto = MODxDBContext.PrecoComDesconto(e.Preco, 10m) })
    .ToListAsync();
```

O EF **traduz** a chamada para SQL, e é o banco que calcula:

```sql
SELECT `MODxFN_PrecoComDesconto`(`m`.`Preco`, 10.0) FROM `MODxExemplo` AS `m`
```

Isso funciona porque o `OnModelCreating` registra a função com `HasDbFunction(...).HasName("MODxFN_PrecoComDesconto")`.
O corpo do método C# `PrecoComDesconto` **nunca roda**: se alguém o chamar fora de uma consulta, ele lança um
erro explicando que deve usar `CalcularPrecoComDescontoAsync`. O método `ListarExemplosComDescontoAsync` é
exatamente essa consulta, pronta.

**c) A procedure: uma lista.**

```csharp
IReadOnlyList<ExemploPorSituacaoLinha> ativos =
    await contexto.ListarExemplosPorSituacaoAsync(MODxSituacao.Ativo);
```

Por dentro, é `Database.SqlQuery<ExemploPorSituacaoLinha>($"CALL MODxSP_ListarExemplosPorSituacao({situacao})")`.
O EF casa cada **coluna** do `SELECT` da procedure com a **propriedade de mesmo nome** da classe
`ExemploPorSituacaoLinha`. Os nomes das colunas são o **contrato** entre o SQL e o C#: renomeou de um lado,
renomeie do outro.

> ⚠️ Um `CALL` não pode ser "embrulhado" em outra consulta. Se você puser `.Where(...)` ou `.OrderBy(...)` antes
> do `ToListAsync`, o EF tenta montar SQL em volta do `CALL` e o MySQL recusa. Filtro e ordem ficam **dentro**
> da procedure.

#### 7.13.4 Como isso é testado

- **Sem banco** (`RotinasTestes`, no `Modulo.Test.Unit`): os `.sql` estão embutidos; a migração cria as duas
  rotinas no `Up` e remove as duas no `Down`; a function declara `DETERMINISTIC`/`NO SQL`; o EF conhece o
  mapeamento da function; e chamá-la fora do LINQ explica o motivo do erro.
- **No MySQL real:** rotina não roda em SQLite, então a execução foi conferida contra o MySQL numa base
  descartável (`casali_valida_rotinas`, apagada no fim). Foram conferidos o valor, o arredondamento, a recusa do
  percentual inválido, a tradução no LINQ, a lista da procedure e o `Down`/`Up` da migração.

#### 7.13.5 Pedindo à IA

```text
Crie uma function no banco que receba o preço e a quantidade e devolva o total com 2 casas,
controlada por migração e com um método no MODxDBContext para chamá-la avulsa e dentro do LINQ.
```

```text
Crie uma procedure que receba um trecho de nome e devolva os exemplos cujo nome contém o trecho,
com o método no MODxDBContext e a classe da linha de resultado.
```

```text
Altere a MODxFN_PrecoComDesconto para aceitar desconto de no máximo 50%, criando a v2 e a migração
que troca a v1 pela v2, com o Down voltando para a v1.
```

```text
Valide as rotinas do banco contra o MySQL numa base descartável e me mostre o resultado de cada chamada.
```

**Quando NÃO usar rotina no banco:** regra de negócio que precisa de mensagem por campo, de outros serviços ou de
testes rápidos fica melhor em C#, no `Service`. Rotina no banco é para cálculo ou consulta que **ganha** por
rodar perto dos dados. Um projeto com regra espalhada entre C# e SQL fica difícil de entender e de testar.

### 7.14 Relatórios: um mini engine de PDF e CSV

No menu **Relatórios → Exemplos por situação** o usuário escolhe filtros e gera o mesmo relatório em dois
formatos: **PDF**, para ler e imprimir, e **CSV**, para abrir no Excel. Por trás está um pequeno **motor de
relatórios** (*mini engine*), a pasta `Relatorios/` do projeto `Back/Treinamento.Core` (a biblioteca transversal do sistema), inspirado no que o sistema CrediSIS usa
(`PDFModel`). Esta seção explica o que foi pedido, por que existe um motor e como ele foi construído com
orientação a objetos.

#### 7.14.1 Os requisitos, por extenso

O pedido foi curto: *"um relatório no menu, em CSV e PDF; o PDF com quebra e totalização; o CSV linear, para o
Excel; iText free para o PDF"*. Antes de programar, vale transformar o pedido em requisitos claros. Com eles,
você sabe o que construir e como provar que ficou certo.

**Requisitos funcionais (o que o sistema faz):**

| # | Requisito | Onde está atendido |
|---|---|---|
| RF1 | O relatório aparece no menu, numa seção própria "Relatórios" | `MenuEstatico.cs` |
| RF2 | Filtros opcionais: **situação** (ou todas) e **trecho do nome** | tela + `FiltroRelatorioExemplos` |
| RF3 | Gera **PDF** com uma linha por exemplo: nome, data de criação e preço | `RelatorioExemplosDefinicao` |
| RF4 | No PDF, os exemplos são **agrupados por situação** (quebra): título do grupo antes, **subtotal** depois (quantidade e soma do preço) | `GeradorPdf` + `QuebraRelatorio` |
| RF5 | No PDF, **total geral** no fim (quantidade e soma) | `GeradorPdf` |
| RF6 | O PDF mostra no cabeçalho **quais filtros** foram usados e **quando** foi emitido | `CabecalhoRelatorio` |
| RF7 | O PDF tem **paginação** "Página X de Y" e repete os **títulos das colunas** em toda página | `RodapePaginacao`, `AddHeaderCell` |
| RF8 | Gera **CSV linear**: uma linha de títulos e **uma linha por exemplo**, sem subtotal e sem total, com a situação em cada linha | `GeradorCsv` |
| RF9 | O CSV abre **certo no Excel em português**: acentos, colunas separadas, números que somam | `GeradorCsv` (`;`, BOM, `1234,56`) |
| RF10 | Filtro inválido é recusado com mensagem em português, campo a campo, **sem gerar arquivo** | `ServicoRelatorioExemplos.Validar` |
| RF11 | Sem registros, o PDF diz isso em vez de sair em branco | `GeradorPdf` |

**Requisitos não funcionais (como o sistema deve ser):**

| # | Requisito | Como foi atendido |
|---|---|---|
| RNF1 | **Reaproveitável:** o próximo relatório não pode custar o mesmo esforço que o primeiro | o motor é genérico; um relatório novo é uma classe de ~30 linhas |
| RNF2 | **Padronizado:** todos os relatórios com a mesma cara, os mesmos formatos de data e moeda, o mesmo rodapé | tudo vem do motor (`EstiloPdf`, `FormatacaoValor`) |
| RNF3 | **Uma fonte só:** PDF e CSV com as mesmas colunas e os mesmos títulos | uma única `DefinicaoRelatorio` alimenta os dois geradores |
| RNF4 | **Seguro:** o CSV não pode virar fórmula maliciosa no Excel (*CSV injection*) | texto que começa com `= + - @` ganha um apóstrofo |
| RNF5 | **Testável sem banco e sem servidor** | o motor não conhece banco nem HTTP; os testes leem o texto do PDF gerado |
| RNF6 | **Biblioteca gratuita** para o PDF | iText Core, edição AGPL (veja 7.14.8) |
| RNF7 | **Acessível:** os botões dizem o que cada formato entrega; erros anunciados ao leitor de tela | `aria-describedby`, `role="alert"` |

#### 7.14.2 Por que um "mini engine" e não um código por relatório?

Imagine fazer o relatório **sem motor**: um método que abre o PDF, desenha o cabeçalho, monta a tabela, controla
a quebra, soma os subtotais, escreve o rodapé… São facilmente **300 a 600 linhas**. O código do `PDFModel` do
CrediSIS tem cerca de 640 linhas só na classe base.

Agora imagine o **segundo** relatório. O caminho natural é copiar e colar o primeiro e trocar as colunas. No
**décimo** relatório:

- existem **dez cópias** da lógica de quebra e de soma. Achou um defeito no subtotal? Corrija dez vezes, e
  torça para não esquecer nenhuma;
- cada relatório ficou **um pouco diferente**: um formata data com hora, outro sem; um tem "Pág. 1/3", outro
  "Página 1 de 3". O usuário percebe e estranha;
- quem chega ao projeto precisa **ler 600 linhas** para mudar uma coluna.

Com um motor, o que **muda** de um relatório para outro (título, colunas, quebra) fica separado do que **é igual**
em todos (desenhar o PDF, escrever o CSV, somar, paginar). O que é igual é escrito **uma vez**, testado **uma
vez** e corrigido **uma vez**.

| | Sem motor (código por relatório) | Com o motor |
|---|---|---|
| Esforço do 1º relatório | alto | alto (construir o motor) |
| Esforço do 10º relatório | alto de novo (cópia + ajustes) | **baixo**: uma classe com as colunas |
| Defeito na soma do subtotal | corrigir em todos | **corrigir em um lugar** |
| Aparência | cada um de um jeito | **igual em todos** |
| Novo formato (Excel `.xlsx`) | reescrever cada relatório | **um gerador novo**, todos os relatórios ganham |
| Testes | um conjunto por relatório | o motor é testado a fundo; cada relatório testa só a sua definição |

> 💡 **"Mini"** porque ele faz só o que precisamos: tabela, quebra, totais, paginação e CSV. Ferramentas
> completas (Crystal Reports, SSRS, FastReport) fazem muito mais, mas são grandes, caras ou difíceis de manter.
> Para o tamanho deste projeto, um motor pequeno e nosso é mais simples de entender e de mudar.

#### 7.14.3 A orientação a objetos aplicada

O motor é um bom exemplo de **orientação a objetos (OOP)** resolvendo um problema real. Os conceitos, um a um:

**1. Abstração: separar o "o quê" do "como".**
`DefinicaoRelatorio<TLinha>` é uma **classe abstrata**: ela descreve **o que** é um relatório (título, colunas,
quebra, total) sem dizer **como** desenhar. Quem lê a definição entende o relatório sem saber nada de PDF.

```csharp
public abstract class DefinicaoRelatorio<TLinha>
{
    public abstract string Titulo { get; }                                  // obrigatório
    public abstract IReadOnlyList<ColunaRelatorio<TLinha>> Colunas { get; } // obrigatório
    public virtual QuebraRelatorio<TLinha>? Quebra => null;                // opcional: padrão "sem quebra"
    public virtual bool TotalGeral => true;                                 // opcional: padrão "com total"
    public virtual OrientacaoPagina Orientacao => OrientacaoPagina.Retrato;
}
```

**2. Herança: cada relatório concreto "é um" relatório.**
`RelatorioExemplosDefinicao` **herda** de `DefinicaoRelatorio<ExemploRelatorioLinha>` e preenche só o que é dele:

```csharp
public sealed class RelatorioExemplosDefinicao : DefinicaoRelatorio<ExemploRelatorioLinha>
{
    public override string Titulo => "Exemplos por situação";
    public override string NomeArquivo => "relatorio-exemplos-por-situacao";

    public override IReadOnlyList<ColunaRelatorio<ExemploRelatorioLinha>> Colunas { get; } =
    [
        new() { Titulo = "Situação",  Tipo = TipoColuna.Texto,    Valor = l => l.Situacao, NoPdf = false },
        new() { Titulo = "Nome",      Tipo = TipoColuna.Texto,    Valor = l => l.Nome,     Largura = 5 },
        new() { Titulo = "Criado em", Tipo = TipoColuna.DataHora, Valor = l => l.CriadoEm, Largura = 2 },
        new() { Titulo = "Preço",     Tipo = TipoColuna.Moeda,    Valor = l => l.Preco,    Largura = 2, Totalizar = true },
    ];

    public override QuebraRelatorio<ExemploRelatorioLinha> Quebra { get; } =
        new() { Titulo = "Situação", Chave = l => l.Situacao };
}
```

O relatório inteiro, em PDF e CSV, está nessas linhas.

**3. Polimorfismo: o gerador trata todos os relatórios do mesmo jeito.**
`GeradorPdf.Gerar(definicao, linhas, cabecalho)` recebe **qualquer** `DefinicaoRelatorio<T>`. Ele não sabe se é o
relatório de exemplos ou um futuro relatório de clientes; pergunta à definição ("qual a quebra?", "tem total
geral?") e cada uma responde do seu jeito, pelos `override`. Um código, muitos comportamentos: isso é
**polimorfismo**.

**4. Encapsulamento: esconder o complicado.**
Como desenhar uma célula, cortar texto longo com "...", reservar espaço para o "de Y" da paginação: tudo isso é
`private` ou `internal` dentro do motor (`Tabela<TLinha>`, `RodapePaginacao`, `EstiloPdf`). Quem escreve um
relatório **não vê** nem precisa entender esses detalhes, e não consegue quebrá-los por engano.

**5. Generics: segurança de tipo.**
O `<TLinha>` faz o compilador conferir que a coluna lê um campo que **existe**. Em `Valor = l => l.Preco`, se
`Preco` for renomeado, o projeto **não compila**. No CrediSIS, cada linha era um `object?[]` e a coluna se ligava
ao dado pela **posição**: trocar a ordem de duas colunas trocava os valores em silêncio.

**6. Composição e delegates: montar com peças.**
A definição é **composta** de objetos menores (`ColunaRelatorio`, `QuebraRelatorio`), cada um com uma
responsabilidade. E o "de onde vem o valor" é uma **função** (`Func<TLinha, object?>`) passada como dado: o
motor chama a função sem saber o que ela faz.

**7. O padrão de projeto: *Template Method*.**
O CrediSIS usa o *Template Method* clássico: a classe base tem o algoritmo fixo (desenhar cabeçalho → tabela →
totais → rodapé) e chama métodos que as filhas preenchem. Aqui a ideia é a mesma, mas separada em duas partes:
a **definição** (que as filhas preenchem) e os **geradores** (o algoritmo fixo). Essa separação permitiu ter
**dois** geradores, PDF e CSV, usando a **mesma** definição.

**8. Princípios SOLID que aparecem aqui:**

- **Responsabilidade única (S):** a definição descreve, o `GeradorPdf` desenha, o `GeradorCsv` escreve texto, o
  repositório busca os dados, o serviço valida o filtro. Cada classe tem um motivo só para mudar.
- **Aberto/fechado (O):** para um **relatório novo**, cria-se uma classe nova sem tocar no motor; para um **formato
  novo** (Excel `.xlsx`), cria-se um gerador novo sem tocar nas definições. O motor está **aberto para extensão
  e fechado para modificação**.
- **Inversão de dependência (D):** o serviço não sabe de onde vêm as linhas; pede pela interface
  `IRepositorioExemplo`. Nos testes, entra um repositório falso.

#### 7.14.4 O que veio do CrediSIS e o que mudou

| No CrediSIS (`PDFModel`) | Aqui (`Treinamento.Core.Relatorios`) | Por quê |
|---|---|---|
| Classe base abstrata com *Template Method* | Definição abstrata + geradores separados | permite PDF **e** CSV com a mesma definição |
| Linha = `object?[]`, coluna ligada por **posição** | Linha = DTO tipado, coluna ligada por **seletor** (`l => l.Preco`) | o compilador confere; não troca valores em silêncio |
| Quebra compara a linha com a **anterior** | Quebra **agrupa** mantendo a ordem de aparição | dados fora de ordem não repetem o grupo |
| Colunas tipadas, larguras proporcionais, totalizáveis | **mantido** | funciona bem |
| Rodapé "Pág. X de Y" com espaço reservado para o total | **mantido** (técnica do `PdfFormXObject`) | é o jeito certo no iText |
| Texto longo truncado com "..." | **mantido** | a linha da tabela não quebra |
| Paleta CrediSIS (verde) | Paleta do Treinamento (a mesma do front) | papel e tela com a mesma cara |
| CSV feito à parte, por relatório | CSV gerado pela **mesma definição** | mesmas colunas, sempre |
| — | Definição **validada** antes de gerar | erro de programação aparece com mensagem clara |

#### 7.14.5 Como os pedaços se ligam

```
 Tela (React)                        Back-end
 ────────────                        ──────────────────────────────────────────────────────────────────
 RelatorioExemplosPagina
   └ api.baixar(GET /api/modulo/relatorios/exemplos/pdf?situacao=1&nome=cane)
                                     RelatorioExemplosController          (Modulo.API)   traduz HTTP
                                       └ ServicoRelatorioExemplos         (Modulo.Service) valida o filtro
                                           ├ IRepositorioExemplo.ListarParaRelatorioAsync   (Modulo.Infra) busca
                                           └ GeradorPdf.Gerar(RelatorioExemplosDefinicao, linhas, cabeçalho)
                                                                          (Treinamento.Core)       desenha
   ◄── arquivo (Content-Disposition: attachment; filename=relatorio-exemplos-por-situacao-…pdf) ──┘
   └ salvarArquivo() → o navegador baixa
```

| Peça | Arquivo | Responsabilidade |
|---|---|---|
| Motor: definição | `Treinamento.Core/Relatorios/Definicao/*` | descrever relatórios (colunas, quebra, tipos) |
| Motor: PDF | `Treinamento.Core/Relatorios/Pdf/*` | desenhar com o iText |
| Motor: CSV | `Treinamento.Core/Relatorios/Csv/GeradorCsv.cs` | escrever o texto linear |
| Motor: formatos | `Treinamento.Core/Relatorios/Formatacao/FormatacaoValor.cs` | data, moeda, número em pt-BR, um jeito para ler e outro para o Excel |
| O relatório | `Modulo.Service/Relatorios/RelatorioExemplosDefinicao.cs` | as colunas e a quebra **deste** relatório |
| Regra | `Modulo.Service/Relatorios/ServicoRelatorioExemplos.cs` | validar filtros, buscar, escolher o formato |
| Dados | `RepositorioExemplo.ListarParaRelatorioAsync` | filtrar e ordenar no banco |
| HTTP | `Modulo.API/Controllers/RelatorioExemplosController.cs` | `GET …/pdf` e `GET …/csv` |
| Tela | `Front/App/src/modulos/relatorios/exemplos/` | filtros, botões, mensagens |
| Download | `core/api/cliente.ts` (`api.baixar`) e `core/arquivo/salvarArquivo.ts` | baixar o arquivo e entregá-lo ao navegador |

**Por que `GET`:** gerar um relatório é uma **leitura**. Pode ser repetida, e a URL descreve exatamente o arquivo
(`…/pdf?situacao=1`).

**Por que a situação chega como número:** se o parâmetro fosse o enum, o ASP.NET recusaria um código inexistente
antes do serviço, com mensagem genérica em inglês. Recebendo o número, quem recusa é o serviço, com 422 e mensagem
em português no campo, o mesmo padrão do CRUD.

#### 7.14.6 O PDF por dentro

- **Cabeçalho:** nome do sistema, título, **filtros usados** ("Filtros: Situação: Ativo · Nome contém
  "cane"") e data e hora da emissão. Um papel impresso sem os filtros não diz o que está mostrando.
- **Tabela:** larguras **proporcionais** (`Largura = 5` ocupa mais que `Largura = 2`); texto à esquerda e números
  à direita; linhas alternadas em cinza claro para o olho não se perder; texto longo cortado com "...".
- **Títulos repetidos:** as células de título entram com `AddHeaderCell`, e o iText as repete sozinho em toda
  página nova.
- **Quebra e subtotal:** as linhas são **agrupadas** pela chave (`Situação`). Cada grupo ganha um título antes e
  um subtotal depois ("Subtotal Ativo — 46 registros … R$ 1.259,25"). O rótulo ocupa as colunas **antes** da
  primeira coluna totalizável, e os totais ficam embaixo das colunas deles.
- **Coluna da quebra:** "Situação" tem `NoPdf = false`. No PDF ela já aparece no título do grupo, e repeti-la em
  toda linha seria ruído. No CSV ela aparece, porque lá não há grupos.
- **Total geral:** destacado no fim, com a contagem de todos os registros.
- **Rodapé:** "Gerado em…" e "Página X de Y". O "Y" só é conhecido no fim; por isso cada página reserva um espaço
  vazio (`PdfFormXObject`), e o número é escrito uma vez só nesse espaço quando o documento termina.
- **Fonte:** Helvetica, que todo leitor de PDF tem e que cobre os acentos do português.

#### 7.14.7 O CSV por dentro — feito para o Excel

"Linear" quer dizer: **uma linha de títulos e depois uma linha por registro**, sem linhas de grupo, de subtotal ou
de total. É o formato que o Excel entende como **tabela**: dá para filtrar, ordenar, somar e montar **tabela
dinâmica**. Totais e grupos, quem precisar, o Excel faz.

```
Situação;Nome;Criado em;Preço
Ativo;Apontador 06;02/11/2026 11:00:00;5,25
Ativo;Borracha 02;01/11/2026 15:00:00;2,25
Inativo;Lápis HB 10;03/11/2026 07:00:00;8,25
```

| Decisão | Por quê |
|---|---|
| Separador **`;`** | no Excel em português a vírgula é o separador **decimal**; com `,` o arquivo abriria tudo numa coluna |
| **UTF-8 com BOM** | sem a "marca" BOM no início, o Excel lê o arquivo como ANSI e "Situação" vira "SituaÃ§Ã£o" |
| Números como **`1234,56`** | sem separador de milhar e sem "R$": assim o Excel reconhece **número** e soma. "R$ 1.234,56" viraria texto |
| Datas **`dd/MM/aaaa HH:mm:ss`** | o formato que o Excel em português reconhece como data |
| Aspas quando preciso | campo com `;`, aspas ou quebra de linha vai entre aspas, e as aspas internas são dobradas (padrão RFC 4180) |
| Fim de linha **CRLF** | o padrão do CSV e do Windows |
| Proteção contra ***CSV injection*** | um nome como `=HYPERLINK(...)` seria executado como **fórmula** ao abrir no Excel. Texto que começa com `= + - @` ganha um `'` na frente e vira texto inofensivo |

> 💡 O PDF e o CSV formatam o **mesmo** número de jeitos diferentes **de propósito**: no PDF, "R$ 1.234,56" é para
> **ler**; no CSV, "1234,56" é para **calcular**. Essa decisão mora num lugar só (`FormatacaoValor`).

#### 7.14.8 iText "free": o que a licença significa

O iText Core tem duas licenças: uma **comercial** (paga) e a **AGPL-3.0** (gratuita), que é a usada aqui, na
versão 9.8.0. A AGPL é uma licença de **software livre** com uma condição forte:

> Se você **distribui** o programa ou o **oferece pela rede** a usuários (como um sistema web), deve disponibilizar
> a esses usuários o **código-fonte completo** do seu sistema, sob a mesma licença.

Para estudo e projeto interno de treinamento, isso não é problema. Para um **produto comercial de código
fechado**, é: nesse caso o caminho é comprar a licença comercial do iText ou trocar a biblioteca. **Essa decisão
é jurídica e da empresa, não do desenvolvedor.** Leia a licença antes de levar o motor para um produto.

Graças ao motor, trocar de biblioteca afeta **só a pasta `Pdf/`**: as definições dos relatórios, o CSV, o serviço e
a tela não mudam. É mais uma vantagem de ter isolado o "como" do "o quê".

#### 7.14.9 Como é testado

| Teste | Onde | Prova |
|---|---|---|
| `GeradorPdfTestes` (11) | `Treinamento.Core.Test.Unit` | lê o **texto** do PDF gerado e confere: cabeçalho, grupos, subtotais com valores, total geral, várias páginas com títulos repetidos e "Página X de Y", texto cortado, acentos, paisagem, dados fora de ordem |
| `GeradorCsvTestes` (12) | idem | BOM, linha por registro, números para Excel, aspas, proteção contra fórmula, data UTC em horário local |
| `DefinicaoRelatorioTestes` (5) | idem | a definição recusa erros de programação com mensagem clara |
| `ServicoRelatorioExemplosTestes` | `Modulo.Test.Unit` | filtro validado (todos os erros de uma vez), texto dos filtros no cabeçalho, nome do arquivo |
| `RelatorioExemplosAPITestes` | `Modulo.Test.Integration` | os dois endpoints de ponta a ponta: tipo, nome do arquivo, conteúdo, 422 e 400 em português |
| `RelatorioExemplosPagina.test.tsx` | `Front/App` | tela: URL com os filtros, download, erro marcando o campo |
| `relatorio-exemplos.spec.ts` | `Front/Tests` (E2E) | no navegador: abrir pelo menu, baixar PDF e CSV de verdade |

> 💡 **Como testar um PDF?** Não dá para "olhar" num teste automático, mas dá para **ler o texto** que está nele.
> O próprio iText tem um extrator (`PdfTextExtractor`), e o teste confere que "Subtotal Ativo — 2 registros R$
> 5,49" está escrito no arquivo.

#### 7.14.10 Limitações conhecidas e próximos passos

- **Grupo que continua na página seguinte** não repete o título do grupo no topo da página nova; os títulos das
  colunas, sim.
- **Volume:** o arquivo é montado em memória. Para dezenas de milhares de linhas, o caminho é gerar em segundo
  plano e avisar o usuário quando estiver pronto.
- **Excel nativo (`.xlsx`):** seria um terceiro gerador usando a **mesma** definição, sem tocar nos relatórios
  existentes.

#### 7.14.11 Pedindo à IA

```text
Crie o relatório "Exemplos por faixa de preço" usando o motor de relatórios: quebra por faixa
(até R$ 10, de R$ 10 a R$ 50, acima de R$ 50), colunas nome, situação e preço, totalizando o preço,
com item no menu Relatórios, tela de filtros, PDF e CSV, e os testes.
```

```text
No relatório Exemplos por situação, acrescente a coluna "Alterado em" e mostre-a no PDF e no CSV.
```

```text
Crie um gerador de Excel (.xlsx) no motor de relatórios, usando a mesma definição dos relatórios
existentes, sem mudar as definições. Antes, me diga qual biblioteca gratuita você usaria e a licença dela.
```

```text
Faça o PDF repetir o título do grupo quando um grupo continuar na página seguinte.
```

```text
Explique, com o código do motor de relatórios aberto, onde estão abstração, herança, polimorfismo e
encapsulamento, e o que aconteceria se não existissem.
```

### 7.15 Documentação da API com Scalar (sem Swagger)

**O que é:** o ASP.NET Core gera o documento **OpenAPI** nativamente (`/openapi/v1.json`), e o **Scalar**
(`/scalar`) o mostra como uma página interativa. Só fica ligado em desenvolvimento.

**Por que:** desde o .NET 9 a geração de OpenAPI é nativa, então o Swashbuckle (biblioteca do Swagger UI)
deixou de ser necessário. O Scalar tem interface moderna e gera exemplos de chamada em várias linguagens.
Ficar desligado em produção evita expor o mapa da API.

### 7.16 Front-end

| Prática | Por quê | Alternativas |
|---|---|---|
| **TypeScript estrito** (sem `any`) | o compilador pega erros que só apareceriam com o usuário usando | JavaScript puro |
| **TanStack Query** para dados do servidor | cache, carregamento, erro e recarga prontos; evita o `useEffect` + `fetch` + `useState` cheio de armadilhas | SWR, Redux Toolkit Query |
| **Cliente HTTP único** (`core/api/cliente.ts`) | erro, cabeçalho e formato tratados num lugar só | axios |
| **React Router** com rotas `lazy` | cada tela só é baixada quando usada, e o carregamento inicial fica pequeno | TanStack Router |
| **CSS Modules + design tokens** (`tokens.css`) | estilo isolado por componente; cores e espaços num lugar só (modo escuro de graça) | Tailwind, styled-components |
| **Menu vindo do back** (`/api/menu`) | o menu muda sem mexer no front; no futuro, pode variar por permissão do usuário | menu fixo no front |
| **Acessibilidade (WCAG 2.2 AA)** | o sistema funciona com teclado e leitor de tela, o que é exigência legal e respeito ao usuário | — |

**O menu sanfona** (`core/menu/MenuSanfona.tsx`) segue o padrão **WAI-ARIA Accordion**: funciona pelo teclado
(setas, Home, End, Enter), avisa o leitor de tela se a seção está aberta ou fechada, lembra as seções abertas
entre visitas e vira **gaveta** no celular. É um bom arquivo para estudar acessibilidade na prática.

---

## 8. Trabalhando com IA (Claude Code)

### 8.1 Como a IA conhece o projeto

A IA não "lembra" de uma conversa para outra: cada conversa começa do zero. O que faz ela trabalhar **do jeito
deste projeto** são quatro peças, que funcionam juntas:

| Peça | Papel | Quando a IA usa |
|---|---|---|
| `CLAUDE.md` | a **regra geral** do projeto | **sempre**, em toda conversa |
| `.claude/skills/` | o **manual de cada área** (back, DASE, front, testes) | só quando o assunto aparece |
| `.claude/settings.json` | a **trava**: o que a IA pode fazer sem perguntar e o que é proibido | em toda ação |
| MCP do DASE | os "botões" para operar a ferramenta (seção 3) | quando mexe no modelo de dados |

### 8.2 O `CLAUDE.md`

**O que é:** um arquivo de texto em Markdown, na raiz do projeto, que o Claude Code **lê automaticamente no
início de toda conversa**. É o "manual do projeto" entregue à IA antes de qualquer pedido. Sem ele, a IA não
saberia que o banco é MySQL nem que o módulo se divide em 4 projetos, e não saberia que é proibido editar o
modelo de dados à mão.

**Por que ele é curto (cerca de 75 linhas):** tudo o que está nele é carregado em **toda** conversa e ocupa
espaço do *contexto*, a "memória de trabalho" da IA. Por isso ele só guarda o que vale para **qualquer** tarefa;
o detalhe fica nas skills.

**O que tem nele:**

| Seção | Conteúdo | Para quê |
|---|---|---|
| **Cabeçalho** | a lista das 4 skills e a regra *"em conflito, a skill manda"* | diz à IA onde está o conhecimento detalhado e qual texto prevalece quando dois divergem |
| **1. O que é** | a stack (.NET 10, EF Core, MySQL, React…), o mapa das pastas, as portas (6010 e 3010) e o banco (`casali`) | a IA se orienta sem precisar varrer o projeto a cada pedido |
| **2. Regras de engenharia** | o resumo das regras: modelo de dados primeiro, 4 projetos por módulo, controller MVC, Scalar sem Swagger, nomes, lookups, validação completa, erro sempre explicado, menu vindo do back, acessibilidade, versões centralizadas | são as regras que valem em qualquer tarefa, mesmo quando a skill da área não foi carregada |
| **3. Como o assistente deve operar** | responder em português, UTF-8, qual terminal usar, validar com fato, o que é "validar" (compilar sem avisos), quando rodar testes, não subir a aplicação, planejar antes, perguntar em vez de supor, nunca fazer commit sem pedido | define o **comportamento** da IA: o que ela faz sozinha e o que depende de você |

> 💡 **Por que as regras são escritas em tom de "sim ou não"** ("nunca", "proibido", "só a pedido")? Porque
> regra com "depende" vira desculpa. Uma regra binária é cumprida ou violada, e dá para cobrar.

### 8.3 As skills

**O que são:** cada skill é uma pasta em `.claude/skills/` com um arquivo `SKILL.md` em duas partes:

1. **O cabeçalho (`description`)** fica sempre visível para a IA, como um índice. Diz **quando** a skill se
   aplica e traz frases em português que costumam aparecer nos pedidos ("criar tabela", "rodar os testes"…).
2. **O corpo** só é **carregado quando a tarefa combina com a descrição**. Você também pode chamar uma skill pelo
   nome, por exemplo digitando `/treinamento-front`.

**Por que existem, em vez de pôr tudo no `CLAUDE.md`:** juntas, as quatro somam cerca de 450 linhas. Carregar
tudo em toda conversa gastaria contexto à toa, porque uma tarefa de tela não precisa saber como se cria uma
chave primária no DASE. Separadas, a IA recebe **o conhecimento certo na hora certa**, e cada assunto tem **um
lugar só** para ser mantido.

#### `treinamento-back` — o back-end em C#

**O que ensina:**
- **Arquitetura:** os 4 projetos (`Common ← Service ← Infra ← API`), quem pode depender de quem e como criar um
  módulo novo.
- **Nomes:** prefixo `MODx`, chave `<Tabela>ID`, siglas maiúsculas, parâmetro `p…`.
- **CRUD novo passo a passo:** do modelo de dados até o item no menu.
- **Regras:**
  - erro de negócio vira 422 e registro inexistente vira 404;
  - auditoria automática e exclusão sem cascata;
  - `CancellationToken` em todo método assíncrono;
  - senha nunca no Git.
- **Scalar sem Swagger**, **migrações** e **o MySQL:** por que o provedor da Oracle, os tipos de coluna e a
  comparação de texto que ignora maiúsculas.

**Por que existe:** é a skill mais usada. Qualquer endpoint, serviço ou repositório passa por ela, e ela garante
que todo CRUD novo saia **igual ao Exemplo**. Sem ela, o projeto viraria uma colcha de estilos diferentes.

#### `treinamento-dase` — o modelo de dados

**O que ensina:**
- **A regra principal:** o modelo vem primeiro, o `.dsorm` só se altera pela ferramenta e arquivo gerado não se
  edita.
- **A sequência exata para criar tabela.** O detalhe nada intuitivo é que a chave primária **nasce na validação**
  do modelo, não ao criar a tabela.
- **Os tipos aceitos:** número decimal se chama `Numeric`.
- **Chaves estrangeiras:** o campo nasce da ligação entre as tabelas.
- **Lookups, dados iniciais, índices** e ligação com tabela de outro módulo.
- **Os templates de geração:** o que mudou em relação ao TootegaERP para virarem EF Core puro.
- **Armadilhas** já encontradas.

**Por que existe:** o DASE tem comportamentos que **não dá para adivinhar**. Sem esta skill, a IA criaria tabela
sem chave primária, criaria à mão o campo da chave estrangeira (e ele ficaria duplicado) ou editaria o arquivo
direto, corrompendo o modelo. A skill transforma erros já cometidos em conhecimento, para que não se repitam.

#### `treinamento-front` — as telas em React

**O que ensina:**
- **Pastas** (`app/`, `core/`, `modulos/`, `paginas/`) e quem pode usar o código de quem.
- **Regras:**
  - TypeScript sem `any`;
  - dados do servidor só pelo TanStack Query;
  - chamadas à API só pelo `cliente.ts`;
  - opções de lista e o menu vêm do back;
  - cores e espaços só pelos *tokens*.
- **O menu sanfona:** teclado, acessibilidade, memória das seções abertas e gaveta no celular.
- **O CRUD de tela:** os 4 arquivos por recurso e as rotas carregadas sob demanda.
- **Acessibilidade WCAG 2.2 AA** e como validar (build, lint e testes).

**Por que existe:** o front é onde mais se cria "cada um do seu jeito". A skill mantém as telas iguais entre si e
acessíveis, e impede atalhos que parecem inofensivos, mas que espalham defeitos: uma chamada à API fora do
cliente, uma lista de opções fixa no código, uma mensagem de erro genérica.

#### `treinamento-testes` — os testes

**O que ensina:**
- **Os 4 projetos de teste:** o que cada um prova e, igualmente importante, o que **não prova**.
- **As ferramentas de apoio:** o repositório falso, o banco em memória, a fábrica da API, a API simulada do front.
- **Por que a integração troca o MySQL por SQLite em memória**, e qual teste confere as migrações.
- **Convenções:** nome `Acao_Condicao_Resultado` e busca de elementos na tela pelo papel e nome acessível.
- **Quando rodar cada tipo de teste** e os comandos exatos.

**Por que existe:** cada coisa deve ser testada na **camada mais barata** que a prova. Sem essa orientação, a
tendência é testar tudo no navegador, o que é lento e frágil, ou repetir o mesmo teste em vários lugares.

### 8.4 O `settings.json` — a trava

As skills dizem **como fazer**; o `.claude/settings.json` diz o que a IA **pode fazer sem pedir licença** e o que é
**proibido**:

- **Liberado:** compilar, criar migração, lint, rodar testes e as consultas de leitura do DASE.
- **Proibido:** editar o `.dsorm` à mão.

Assim, a regra mais importante do modelo de dados não depende de a IA "lembrar": a própria ferramenta a impede.

> 💡 **Resumo:** o `CLAUDE.md` é a regra geral, sempre presente; as skills são o manual de cada área, abertas
> quando o assunto aparece; o `settings.json` é a trava que garante o essencial.

### 8.5 Boas práticas ao trabalhar com IA

1. **Seja específico.** "Crie a tabela Cliente com Nome (120, obrigatório) e CPF (11, único)" rende muito mais
   que "faça um cadastro de clientes".
2. **Peça o plano antes do código** em coisas grandes. Revise o plano; é mais barato corrigir a ideia do que
   o código.
3. **Revise tudo o que a IA produz.** Ela erra, às vezes com muita confiança. O Cockpit mostra o *diff* de
   cada alteração: leia. Se não entendeu, pergunte *"por que você fez assim?"*.
4. **Exija fato, não opinião.** "Compilou?", "rodou o teste?", "consultou o banco?". As regras deste projeto
   mandam a IA validar antes de afirmar.
5. **Use a IA para aprender, não só para produzir.** Peça explicações: *"explique linha a linha o
   RepositorioExemplo"*, *"por que AsNoTracking?"*, *"quais alternativas existem para este padrão?"*.
6. **Quando a IA errar por falta de regra, ensine o projeto.** Corrija e peça para registrar a regra no
   `CLAUDE.md` ou na skill certa. A próxima conversa já começa sabendo.
7. **Commit é decisão sua.** As regras proíbem a IA de commitar sem pedido explícito.

### 8.6 Leia a conversa que construiu este projeto

Este projeto inteiro foi construído numa conversa entre um programador e um agente de IA. O arquivo
**[`Docs/dialogo-programador-ia.html`](Docs/dialogo-programador-ia.html)** reproduz essa conversa: abra no
navegador.

**O que tem nele:** só o **diálogo**. Os pedidos do programador, as explicações e decisões do agente e as perguntas
que o agente fez (com a resposta escolhida). O raciocínio interno e os detalhes técnicos de cada ação (comandos,
saídas de terminal, conteúdo dos arquivos) foram retirados; no lugar deles há uma linha *"⚙ Nos bastidores"*
dizendo quanto trabalho foi feito naquele trecho (ex.: "14 ações: 12 arquivos criados, 1 edição").

**Por que ler:** é a melhor forma de ver, na prática, o que as seções 8.5 e 9 recomendam:

- pedidos **curtos** do programador viram trabalho grande, porque as regras (`CLAUDE.md` e skills) já dizem o *como*;
- o agente **explora antes de agir**, **pergunta** quando a decisão é do programador e **registra** o que decidiu;
- o programador **corrige o rumo** com mensagens de uma linha, às vezes no meio do trabalho;
- o agente **mostra prova** do que afirma (compilou, testou, consultou o banco) e **admite os próprios erros**.

**Como foi gerado:** o Tootega Cockpit exporta cada sessão em `.cockpit/TimeLine/` (fora do Git, por ser grande e
pessoal). O programa `Docs/gerar-dialogo.cs` lê essa exportação e monta o HTML enxuto. Para atualizá-lo depois de
mais conversa:

```text
Exporte de novo a sessão pelo Cockpit e regere o Docs/dialogo-programador-ia.html com o Docs/gerar-dialogo.cs.
```

---

## 9. Pedindo à IA: uma tabela nova com CRUD completo

Neste projeto, o trabalho repetitivo é feito **pela IA**. O seu papel é **descrever bem o que quer**, **acompanhar**
e **revisar**. As regras de como fazer já estão no `CLAUDE.md` e nas skills; o prompt só precisa dizer **o quê**.

### 9.1 O prompt completo

Copie, troque os campos pelos do seu caso e envie:

```text
Crie a tabela Cliente no módulo Modulo, com CRUD completo seguindo o padrão do projeto:
- Nome: texto de até 120, obrigatório, sem repetir;
- CPF: texto de 11, obrigatório, único;
- Email: texto de até 150, opcional;
- Limite de crédito: decimal (18,2), não pode ser negativo;
- Situação: usar a lookup MODxSituacao que já existe.
Crie no MER pelo DASE, gere o código e a migração, faça back, item no menu "Módulo",
telas de lista e formulário, e os testes. Antes de começar, me mostre o plano.
```

**Por que este prompt funciona:**

- **Diz cada campo com tipo, tamanho e regra.** A IA não precisa adivinhar, e é a regra ("sem repetir", "não pode
  ser negativo") que vira validação no serviço e teste unitário.
- **Aponta o que já existe** ("usar a lookup MODxSituacao"), em vez de deixar a IA criar outra igual.
- **Pede o plano antes.** Corrigir uma ideia custa uma frase; corrigir dez arquivos custa uma tarde.
- **Não explica *como* fazer.** Nomes, camadas, ordem e formato de erro já estão nas skills; repetir isso no
  prompt só abre espaço para contradição.

### 9.2 O mesmo trabalho, em etapas

Para aprender (ou em tabelas mais complexas), peça uma etapa por vez e revise cada uma antes da próxima:

```text
1) Modele no MER a tabela Cliente com <campos>. Valide, salve, gere o código e crie a migração.
   Me mostre a migração gerada antes de seguir.
```

```text
2) Faça o back do Cliente: DTOs, porta, serviço com as validações, repositório, controller e o item
   no menu. Escreva os testes unitários do serviço e do repositório e rode só eles.
```

```text
3) Faça as telas do Cliente (lista com busca e exclusão, formulário de inclusão e edição) e os testes
   delas. Rode o build, o lint e os testes das telas novas.
```

### 9.3 Pedidos de acompanhamento

```text
Adicione à tabela Cliente o campo Telefone, texto de até 20, opcional, e leve a mudança até a tela.
```

```text
Crie a lookup TipoCliente com os valores Pessoa Física e Pessoa Jurídica e ligue o Cliente a ela.
```

```text
Explique linha a linha o ServicoCliente que você criou e por que cada validação está ali.
```

```text
Revise o CRUD do Cliente contra as regras do CLAUDE.md e das skills e liste o que estiver fora do padrão.
```

### 9.4 O que acompanhar enquanto a IA trabalha

- **O diagrama do DASE:** a tabela aparece nele em tempo real. Confira nomes, tamanhos e ligações.
- **A migração gerada:** peça para ver. Um *"may result in the loss of data"* precisa de explicação antes de seguir.
- **Os diffs no Cockpit:** leia o serviço (é onde está a regra de negócio) e os testes (são a prova de que ela
  funciona).
- **O relatório final:** a IA deve dizer o que compilou, quais testes rodou e o resultado. Se não disser,
  pergunte.

---

## 10. Testes

| Projeto | Testa | Velocidade | Precisa de |
|---|---|---|---|
| `Back/Modulo.Test.Unit` | regras do serviço, repositório e DbContext (SQLite **em memória**) | segundos | nada |
| `Back/Modulo.Test.Integration` | a API inteira, com o MySQL trocado por **SQLite em memória** | segundos | nada |
| `Front/App` (`*.test.tsx`) | componentes e telas, com a API **simulada** | segundos | nada |
| `Front/Tests` | o usuário no **navegador real**, contra a pilha inteira | minutos | back, front e MySQL |

**Pedindo testes à IA:**

```text
Rode os testes unitários e de integração do back e me diga quantos passaram e, se algum falhou, por quê.
```

```text
Rode só os testes do ServicoExemplo.
```

```text
Rode os testes do front e o lint.
```

```text
Rode os testes E2E. Se for a primeira vez, instale o que faltar, inclusive os navegadores do Playwright.
```

```text
Escreva os testes que faltam para a regra "nome não pode repetir" do Cliente, na camada certa, e rode só eles.
```

```text
Este teste falhou: <cole a mensagem>. Descubra se o defeito está no teste ou no código e me explique antes de corrigir.
```

**Por que o último prompt pede explicação antes da correção:** quando um teste falha, às vezes o errado é o
teste, às vezes é o código. Uma IA apressada pode "consertar" o teste para ele passar, escondendo o defeito
real. Pedir o diagnóstico primeiro deixa a decisão com você.

**Por que tantos tipos?** É a **pirâmide de testes**: muitos testes pequenos e rápidos na base, poucos testes
grandes e lentos no topo. Cada coisa se prova na camada mais barata que a alcança. Uma regra de negócio se
testa no serviço, em milissegundos; não vale abrir um navegador para isso.

**Por que consultar pelo "papel" nos testes de tela** (`getByRole('button', { name: 'Gravar' })`)? Porque é
assim que o usuário e o leitor de tela encontram as coisas. Se o teste não acha o botão pelo papel, a tela tem
um problema de acessibilidade.

O E2E aproveita back e front se já estiverem no ar; senão sobe os dois (com a base MySQL `casali_e2e`, separada
da de desenvolvimento) e os derruba no fim.

---

## 11. Problemas comuns

A regra geral é: **cole o erro e peça o diagnóstico**. O prompt abaixo serve para qualquer um deles.

```text
Deu este erro: <cole a mensagem inteira>. Descubra a causa, me explique em poucas linhas e proponha
a correção antes de aplicar.
```

Os mais comuns, para você reconhecer:

| Sintoma | Causa provável | Prompt |
|---|---|---|
| `MSB3026 ... being used by another process` no build | o back está rodando e trava a pasta `bin` | *"O build falhou com MSB3026. Derrube o back que está rodando e compile de novo."* |
| `Unable to connect to any of the specified MySQL hosts` | o serviço do MySQL está parado | *"O back não conecta ao MySQL. Verifique se o serviço do MySQL está rodando e me diga como iniciá-lo."* |
| `Access denied for user 'root'@'localhost'` | a senha do seu MySQL não é `senhas` | *"A senha do root do meu MySQL é <sua senha>. Ajuste a conexão de desenvolvimento do back."* |
| `A string de conexão 'DefaultConnection' do MySQL está vazia` | o back não subiu como *Development* | *"O back reclama de conexão vazia. Descubra em qual ambiente ele subiu e corrija."* |
| Front mostra "Não foi possível falar com o servidor" | o back está fora do ar | *"O front não fala com o back. Verifique se o back está no ar e suba-o se não estiver."* |
| A IA diz que não acha o modelo `.dsorm` | VS Code aberto em outra pasta, ou ponte do DASE desligada | abra esta pasta no VS Code e peça: *"Verifique o MCP do DASE: workspace, ponte e modelo aberto."* |
| `The Entity Framework tools version ... is older` | `dotnet-ef` desatualizado (é só um aviso) | *"Atualize o dotnet-ef para a versão do EF Core deste projeto."* |

> 💡 **Por que "explique antes de corrigir"?** Erro é a melhor aula. Se a IA corrige calada, você não aprende
> nada e não percebe quando a correção mascara o problema em vez de resolvê-lo.

---

## 12. Glossário

| Termo | Significado |
|---|---|
| **API** | o conjunto de endereços (rotas) que o front chama para pedir ou enviar dados |
| **Controller** | classe que recebe as requisições HTTP de um recurso e devolve a resposta |
| **DTO** | *Data Transfer Object*: objeto simples só para transportar dados entre camadas |
| **Entity Framework (EF Core)** | biblioteca que traduz classes C# em tabelas e consultas LINQ em SQL (um *ORM*) |
| **DbContext** | a "sessão" com o banco no EF: sabe as tabelas e grava as mudanças |
| **Migração** | arquivo C# que descreve uma mudança no banco (criar tabela, adicionar coluna), aplicado em ordem |
| **MER** | Modelo Entidade-Relacionamento: o desenho das tabelas e de como se ligam |
| **Lookup** | tabela pequena de valores fixos (Ativo/Inativo) usada por outras tabelas |
| **Seed** | dados iniciais gravados junto com a criação da tabela |
| **Injeção de dependência** | o ASP.NET cria e entrega os objetos que cada classe pede no construtor, em vez de a classe criá-los |
| **Porta (interface)** | contrato que diz *o que* precisa ser feito, sem dizer *como* (`IRepositorioExemplo`) |
| **MCP** | *Model Context Protocol*: padrão que permite à IA usar ferramentas externas com segurança |
| **Skill** | arquivo de conhecimento que a IA carrega quando o assunto da tarefa pede |
| **OpenAPI** | formato padrão que descreve uma API; o **Scalar** o transforma em página interativa |
| **E2E** | *end-to-end*: teste que usa o sistema inteiro, como um usuário, no navegador |
| **MySQL** | banco de dados relacional open source; o EF Core fala com ele pelo provedor `MySql.EntityFrameworkCore` |
