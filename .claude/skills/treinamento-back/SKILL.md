---
name: treinamento-back
description: >-
  Regras do back-end do Treinamento: .NET 10, ASP.NET Core com controllers MVC, EF Core padrão (MySQL, provedor
  oficial MySql.EntityFrameworkCore), sem framework própria. Cobre a arquitetura de módulo em 4 projetos (Common / Service / Infra / API)
  mais o host Launcher, a direção das dependências, nomenclatura (prefixo `MODx`, PK `<Tabela>ID`, parâmetros
  `p`, siglas maiúsculas), o passo a passo de um CRUD novo (DTO → porta → serviço → repositório → controller →
  injeção → menu), o tratamento de erro (NegocioExcecao → 422 com erros por campo, NaoEncontradoExcecao → 404),
  auditoria no SaveChanges, migração e o checklist de build. Use sempre que o trabalho tocar `Back/`, um `.cs`,
  `.csproj`, controller, serviço, repositório, DbContext, injeção de dependência, appsettings ou migração —
  inclusive pedido em português ("criar endpoint", "novo serviço", "CRUD", "regra de negócio", "validação").
  Mudança de DADOS (tabela, campo, FK) começa pela skill treinamento-dase.
---

# Back do Treinamento

## 1. Arquitetura

```
Back/
  Directory.Build.props      net10.0, nullable, usings — herdado por todo projeto
  Directory.Packages.props   versões de pacote (gestão central) — .csproj cita pacote SEM versão
  MER-Modulo.dsorm           modelo de dados do módulo (só via DASE)
  Launcher/                  host executável: compõe módulos, migra no boot, menu estático
  Modulo.Common/             vocabulário: Lookups (gerado), Contratos (DTO), Portas (interfaces), Excecoes
  Modulo.Service/            regra de negócio — depende só do Common
  Modulo.Infra/              EF Core: Persistencia/ (gerado + DbContext à mão), Repositorios/, Migrations/
  Modulo.API/                controllers + Configuracao/ (InjecaoModulo, filtro de exceção, usuário atual)
  Treinamento.Core/          biblioteca TRANSVERSAL (sem banco, sem HTTP), uma pasta por assunto:
    Relatorios/              motor de relatórios (definição → PDF iText e CSV)
```

**Direção das dependências (binária):** `Common ← Service ← Infra ← API ← Launcher`. O Service **não conhece EF
nem HTTP**: fala com dado pelas **portas** do Common, implementadas na Infra. A entidade do EF **nunca** sai da
Infra — a fronteira é o DTO.

**`Treinamento.Core`** é usado por qualquer módulo (hoje, pelo `Modulo.Service`) e **não depende de módulo nenhum**:
nada de negócio entra nele. Assunto novo e genérico ⇒ pasta e namespace próprios (`Treinamento.Core.<Assunto>`).

Módulo novo = os mesmos 4 projetos (`<Nome>.Common/Service/Infra/API`) + `MER-<Nome>.dsorm` em `Back/`, entrada
na `Treinamento.slnx` (pasta de solução `/<Nome>/`), `AddXxxAPI` no `Program.cs` e o `Migrate()` do contexto na
ordem das dependências.

## 2. Nomenclatura

- Tabela/entidade com prefixo do módulo: `MODx<Nome>`. PK: `<Tabela>ID`. FK: o nome da PK de destino; duas FKs
  para a mesma tabela: `Motivo`+`ID`.
- **Siglas sempre maiúsculas** em identificador (`ID`, `DTO`, `API`, `HTTP`, `CPF`).
- Parâmetro com prefixo `p` (`pID`, `pDados`, `pCancelamento`); campo privado com `_` (`_Usuario`).
- **Um tipo por arquivo** (exceto enum gerado), nome do arquivo = nome do tipo.
- Código e mensagens em **português**; termos técnicos consagrados ficam no original.

## 3. CRUD novo — passo a passo (modelo: Exemplo)

1. **MER** (skill `treinamento-dase`): tabela, campos, FKs, lookup, seed → validar → salvar → gerar.
2. **Migração** (§5).
3. `Common/Contratos/<X>DTO.cs` (leitura) e `<X>GravacaoDTO.cs` (escrita) — `record`.
4. `Common/Portas/IRepositorio<X>.cs` — Listar, Obter, Incluir, Alterar, Excluir (+ consultas de regra, ex.: `ExisteNome`).
5. `Service/Servicos/Servico<X>.cs` — valida **tudo** e lança `NegocioExcecao` com **todos** os erros por campo;
   não encontrado ⇒ `NaoEncontradoExcecao`.
6. `Infra/Persistencia/Repositorios/Repositorio<X>.cs` — `internal sealed`; leitura `AsNoTracking()` projetada
   direto no DTO; exclusão por `ExecuteDeleteAsync`; registrar em `InjecaoModuloInfra`.
7. `API/Controllers/<X>Controller.cs` — `[ApiController]`, rota no atributo (`api/<modulo>/<recursos>`), só traduz
   HTTP: `GET` lista/item, `POST` → 201 `CreatedAtAction`, `PUT` → 204, `DELETE` → 204. Registrar o serviço em
   `InjecaoModulo`.
8. **Menu**: item em `Launcher/Menu/MenuEstatico.cs` com a rota do front.
9. Front: skill `treinamento-front` §4.

## 4. Regras binárias

- **Endpoint é controller MVC**; o host só chama `MapControllers()`. Minimal API não.
- **Erro mudo é defeito**: mensagem diz o que aconteceu, por quê e, quando cabe, o que fazer. "Ocorreu um erro"
  é bug. Erro por campo leva o **nome da propriedade** do DTO (`nameof`).
- `NegocioExcecao` ⇒ 422 `ValidationProblemDetails`; `NaoEncontradoExcecao` ⇒ 404 `ProblemDetails`
  (`FiltroNegocioExcecao`). Controller não faz `try/catch` para isso.
- **Auditoria** (`DataCriacao/DataAlteracao/UsuarioCriacaoID/UsuarioAlteracaoID`) é carimbada no `SaveChanges`
  do DbContext — repositório não as preenche.
- **Exclusão física em cascata é proibida**: o DbContext força `DeleteBehavior.Restrict`.
- Todo método assíncrono recebe e repassa `CancellationToken`.
- **UUID legítimo** (`Guid.NewGuid()`), nunca sequencial à mão.
- **Minimizar NULL**: campo obrigatório por padrão; string vazia em vez de null quando "ausente" é válido.
- Segredo não entra em `appsettings.json` versionado — `dotnet user-secrets` no Launcher.

## 4-bis. Documentação da API — OpenAPI nativo + Scalar (sem Swagger)

- Documento gerado pelo **`Microsoft.AspNetCore.OpenApi`** (nativo do ASP.NET Core) em `/openapi/v1.json`;
  interface **Scalar** em `/scalar` (`Launcher/Configuracao/DocumentacaoAPI.cs`).
- **Proibido Swashbuckle / Swagger UI / NSwag** (binário). O teste `DocumentacaoAPITestes.Swagger_NaoExiste` cobra.
- Ligada só com `DocumentacaoAPI:Habilitada = true` (vem ligada no `appsettings.Development.json`; desligada por
  omissão, logo fora de produção).
- Controller novo aparece sozinho. Declare os retornos com `[ProducesResponseType]` (201/204/404/422) para o
  documento dizer o que cada rota devolve. `MapOpenApi`/`MapScalarApiReference` são infraestrutura do host — a
  regra "endpoint é controller" vale para a API de negócio.

## 5. Migração

```powershell
dotnet ef migrations add <Nome> --project Back/Modulo.Infra --startup-project Back/Launcher --context MODxDBContext --output-dir Migrations
```

Ler a migração gerada antes de seguir. Migração aplicada não se edita. Esqueceu a migração depois de mudar o
modelo? O `MigracoesTestes` (unitário) falha.

### 5.1 Banco: MySQL 8

- Provedor **oficial da Oracle**, `MySql.EntityFrameworkCore` (`UseMySQL`, com "SQL" maiúsculo). O Pomelo, mais
  popular, **não tem versão para o EF Core 10** — não troque sem conferir isso.
- O provedor pede `Microsoft.EntityFrameworkCore.Relational` 10.0.12; o `Directory.Packages.props` o fixa na
  versão do EF do projeto. Sem isso o build acusa conflito (MSB3277).
- Conexão de desenvolvimento: `Back/Launcher/appsettings.Development.json` (`localhost:3306`, base `casali`,
  usuário `root`). O `appsettings.json` **não** tem credencial; outros ambientes usam a variável
  `ConnectionStrings__DefaultConnection`. Conexão vazia ⇒ o boot falha com mensagem que diz onde configurar.
- Tipos no MySQL: `Guid` → `char(36)`, `DateTime` → `datetime(6)`, `decimal` → `decimal(p,s)`, `string` com
  tamanho → `varchar(n)`.
- A collation padrão do MySQL 8 (`utf8mb4_0900_ai_ci`) **não diferencia maiúsculas nem acentos** na
  comparação: `Nome == "caneta"` acha "Caneta". O teste em SQLite diferencia — regra que dependa disso se
  prova no E2E.
- O Launcher aplica as migrações no boot (`Banco:MigrarNoBoot`).

### 5.2 Relatórios (PDF e CSV) — sempre pelo motor `Treinamento.Core.Relatorios`

Modelo: `Modulo.Service/Relatorios/RelatorioExemplosDefinicao.cs` + `ServicoRelatorioExemplos` +
`RelatorioExemplosController`. Regras binárias:

- **Relatório novo = classe que herda `DefinicaoRelatorio<TLinha>`** (título, nome do arquivo, colunas, quebra). Nunca
  desenhar PDF nem montar CSV fora do motor.
- **A definição mora no Service** (`<Modulo>.Service/Relatorios/`); a linha (`TLinha`) é um `record` no Common; a busca
  é método do repositório (filtra e ordena no banco, sem paginação).
- **Colunas por seletor tipado** (`Valor = l => l.Campo`). `Totalizar` só em numérico; a 1ª coluna do PDF não
  totaliza (é o rótulo). Coluna da quebra: `NoPdf = false` (já vira o título do grupo) e presente no CSV.
- **PDF = quebra + subtotal + total geral; CSV = LINEAR** (títulos + uma linha por registro; sem subtotal/total).
  CSV: `;`, UTF-8 com BOM, CRLF, `1234,56`, proteção contra fórmula — tudo no `GeradorCsv`, não se reimplementa.
- **Endpoint `GET …/pdf` e `GET …/csv`**, filtros na query; enum chega como **número** (`short?`) e o serviço valida
  (422 em português). Devolver `File(conteudo, tipo, nome)` — o nome vem do motor, com data e hora.
- **iText 9 (AGPL-3.0)**: o uso fica restrito à pasta `Treinamento.Core/Relatorios/Pdf/`. Trocar de biblioteca mexe só ali.
- **Teste**: definição nova ⇒ `Definicao.Validar()` num unitário; conferir o PDF pelo **texto extraído**
  (`PdfTextExtractor`), nunca só "gerou bytes".

### 5.3 Rotinas no banco (FUNCTION e PROCEDURE) — criadas por migração, chamadas pelo DbContext

Modelo: `MODxFN_PrecoComDesconto` (function, devolve valor) e `MODxSP_ListarExemplosPorSituacao` (procedure,
devolve lista). Regras binárias:

- **Nome** com o prefixo do módulo: `MODxFN_<Nome>` (function), `MODxSP_<Nome>` (procedure).
- **SQL em arquivo VERSIONADO** `Modulo.Infra/Persistencia/Rotinas/<Rotina>.vN.sql`, embutido
  (`EmbeddedResource`), lido por `RotinasSQL.Ler("<Rotina>.vN")`. **Arquivo `.vN` aplicado é imutável.**
- **Criar** = migração (`migrations add` sai VAZIA; escreve-se à mão): `Up` → `DROP … IF EXISTS` +
  `RotinasSQL.Ler(".v1")`; `Down` → `DROP … IF EXISTS`. **Alterar** = novo `.v(N+1).sql` + migração nova cujo `Up`
  aplica a vN+1 e cujo `Down` reaplica a vN. Nunca editar a migração nem o `.sql` antigos.
- **Function precisa de `DETERMINISTIC` e `NO SQL`/`READS SQL DATA`**: o MySQL local tem binary log ligado e
  `log_bin_trust_function_creators=0` (apurado em 2026-11-09, MySQL 8.0.46) ⇒ sem isso, erro 1418.
- **Recusa com `SIGNAL SQLSTATE '45000'`** e mensagem que diz o que e por quê (erro mudo é defeito).
- **Chamada pelo DbContext**, em `MODxDBContext.Rotinas.cs`:
  - function avulsa: `Database.SqlQuery<T>($"SELECT <fn>({p}) AS Value").SingleAsync()`;
  - function no LINQ: método `static` + `HasDbFunction(...).HasName(...)` em `ConfigurarRotinas`; o corpo lança
    `NotSupportedException` que explica a alternativa;
  - procedure: `Database.SqlQuery<Linha>($"CALL <sp>({p})").ToListAsync()` — **nada de LINQ antes do
    `ToListAsync`** (o EF tentaria compor SQL em volta do `CALL`). Colunas do `SELECT` = propriedades da classe
    de linha.
  - Sempre `FormattableString` (parâmetros), nunca concatenação.
- **Teste**: rotina não roda em SQLite. `RotinasTestes` (unitário) prova a ligação (script embutido, Up/Down,
  mapeamento). A execução se valida contra o MySQL numa base DESCARTÁVEL (`casali_valida_*`, apagada no fim),
  nunca na `casali`.

## 6. Validação antes de relatar

```powershell
dotnet build Treinamento.slnx
```

Build com **0 erros e 0 avisos**. Aviso de pacote vulnerável (NU190x) se corrige fixando a versão do transitivo em
`Directory.Packages.props`, nunca suprimindo.
