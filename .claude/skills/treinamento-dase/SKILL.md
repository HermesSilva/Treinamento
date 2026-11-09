---
name: treinamento-dase
description: >-
  DASE (Design-Aided Software Engineering) no projeto Treinamento — a ferramenta de modelagem de dados
  e seu servidor MCP, ÚNICO caminho autorizado para mexer no modelo de dados. Cobre a regra de que toda
  mudança de dados nasce no MER (`Back/MER-<Modulo>.dsorm`) ANTES do código, a sequência exata de criação
  de tabela (a PK nasce no `dase_validate`, não no `add_table`), o catálogo de 13 tipos, FK, lookup, seed,
  índice, espelho de outro módulo, a geração de código pelos templates `.DASE/Templates/csharp-efcore`
  (EF Core PADRÃO, sem framework) e a migração depois do MER. Use esta skill sempre que o trabalho tocar o
  MER ou um `.dsorm`, criar/renomear/remover tabela, campo, lookup, FK, índice ou seed, mudar tipo/tamanho
  de coluna, planejar migração, mexer nos templates do DASE ou chamar qualquer tool `dase_*` — inclusive
  pedido em português ("criar tabela", "adicionar campo", "mexer no MER", "modelar o banco", "gerar a
  migração", "regerar as entidades") e mesmo quando o pedido não diz "DASE". NUNCA editar `.dsorm` à mão.
---

# DASE no Treinamento

**DASE** é a ferramenta de MER/ORM da Tootega. O modelo é o arquivo **`.dsorm`** — um por módulo, ao lado
dos projetos do módulo: **`Back/MER-Modulo.dsorm`** (módulo `Modulo`, prefixo de tabela `MODx`).

Contrato bruto das tools (parâmetros, respostas, erros): **`.DASE/MCP_API_SPEC.md`**.
Catálogo de tipos e o mapeamento para C#: **`.DASE/ORM.Types.json`**.

## 1. Regra soberana — o MER vem primeiro, e só pelo MCP

Toda mudança **de dados** (tabela, campo, tipo, tamanho, FK, índice, lookup, seed) entra **primeiro no
MER**; o código (entidade, configuração, `DbSet`, migração) **espelha o MER**, nunca o contrário.

1. Alterar o MER pelo MCP (`dase_*`).
2. `dase_validate` → `dase_save_document` → `dase_cmd_generate_orm_code`.
3. `dotnet build`, depois a migração (§7).

**O `.dsorm` só se edita pelo MCP.** Proibido `Write`/`Edit`/script no XML — ler é permitido, escrever não.
MCP fora do ar ⇒ a mudança de dados **para** até ele voltar; não se contorna.

**Arquivo gerado não se edita.** Tudo em `Persistencia/Entidades/*.Design.cs`, `Persistencia/Configurations/`,
`Persistencia/Lookups/`, `Persistencia/<Prefixo>DBContext.Design.cs` e `Common/Lookups/` é gerado. Comportamento
extra da entidade vai num `partial` com o mesmo nome **sem** `.Design` (ex.: `MODxExemplo.cs`). Configuração extra
que o MER não expressa vai no `OnModelCreating` do `MODxDBContext.cs` (escrito à mão) — e é exceção a justificar.

## 2. Antes de tocar em qualquer coisa

| Passo | Tool | Confirmar |
|---|---|---|
| A ponte está de pé? | `dase_status` | o **workspace** tem de ser `d:\Tootega\Source\Treinamento`. Outro workspace ⇒ o MCP edita o MER de OUTRO projeto |
| O modelo certo? | `dase_open_document` | passe **sempre** `document: "MER-Modulo.dsorm"` em toda chamada |

## 3. Criar tabela — a PK nasce no `validate`

1. `dase_add_table` (nasce sem campo, sem PK). Nome com prefixo: `MODx<Nome>`.
2. `dase_update_property` na tabela, chave **`PKType`** (`Guid`, `Int64`, `Int32`, `Int16`, `Int8`). A chave é
   `PKType`, sem espaço — `"PK Type"` é recusado.
3. Se for lookup: `Stereotype` = `Lookup` (PK **Int16**).
4. **`dase_validate`** — é ele que **materializa a PK** (nome `ID`).
5. `dase_rename_field` de `ID` para **`<Tabela>ID`** (`MODxExemploID`).
6. Demais campos por `dase_add_field` (sempre com `dataType`). Tamanho: `dase_update_property` → `Length`
   (e `Scale` no `Numeric`). O `fieldId` sai lendo o `.dsorm` (leitura é permitida).
7. `dase_validate` → `dase_save_document`.

⚠️ `validate` "limpo" **não** acusa tabela sem PK — confira com `dase_get_table`.

## 4. Tipos

| Capacidade | Tipos |
|---|---|
| Todos | `Text`, `Date`, `DateTime`, `Binary`, `Boolean`, `Guid`, `Int8`, `Int16`, `Int32`, `Int64`, `Numeric`, `String`, `Enum` |
| Podem ser PK | `Guid`, `Int8`, `Int16`, `Int32`, `Int64` |
| Aceitam Length | `Text`, `Binary`, `Numeric`, `String` |
| Aceitam Scale | só `Numeric` |

- **Decimal chama-se `Numeric`** (Length = precisão, Scale = escala). O aviso *"Scale is only applicable for
  Decimal fields"* é **falso positivo** do validador — não tire a escala.
- `String` com `Length` vira `HasMaxLength(n)`; sem `Length`, texto sem limite (`longtext` no MySQL). Use `Text` só
  para texto longo de verdade.

## 5. FK, lookup, índice e seed

- **O campo da FK nasce da ligação**: `dase_add_reference` (source → target) cria o campo com o nome da PK de
  destino. **Nunca** crie o campo antes — duplica. Renomeie depois se preciso (FK múltipla para a mesma tabela =
  `Motivo`+`ID`).
- **`dase_validate` DEPOIS da reference** — é ele que resolve o tipo do campo FK. Sem isso o gerador emite `string`
  e a migração falha. Campo FK não aceita `DataType` (recusa de propósito).
- FK para lookup vira **o enum** na entidade (`public MODxSituacao MODxSituacaoID`).
- **Enumerado ⇒ tabela-lookup + FK**, nunca enum/texto solto numa coluna. Colunas da lookup: PK `Int16` e
  `Valor` (String 120, a descrição em português); opcional `Sigla` (String 20).
- **Seed**: `dase_save_seed` **substitui** todas as linhas (leia com `dase_get_seed` antes). Em lookup, cada linha
  leva `"$Member"` com o nome do membro do enum (`"Ativo"`). Sem ele o nome é inventado do rótulo.
- **Índice é do MER**: `dase_get_indexes` / `dase_save_indexes` (*full replace*: único, multi-coluna, `INCLUDE`,
  filtro). Índice escrito à mão na configuração é dívida.
- **Espelho de outro módulo** (FK para tabela de outro MER): `ImportModels` no elemento `"model"` (caminhos
  relativos à raiz do workspace, separados por `|`) → `dase_get_shadow_options` → `dase_add_shadow_table` →
  `dase_add_reference`. O gerador cria a entidade em `Entidades/Espelho/`, herdando a do dono, **excluída da
  migração** deste módulo. Criou a tabela de origem na mesma sessão? Reescreva `ImportModels` com o mesmo valor
  para forçar a releitura.

## 6. Geração de código — templates `csharp-efcore` (EF Core padrão)

Os templates em `.DASE/Templates/csharp-efcore` derivam dos do TootegaERP, **refatorados para EF Core puro**
(nenhuma dependência de `Tootega.Core`):

| Antes (TootegaERP) | Agora (Treinamento) |
|---|---|
| `XEntidadeAuditavel` (plataforma) | `<Prefixo>EntidadeAuditavel` **gerada** no módulo (`EntidadeBase.tpl`) |
| `XBaseEntityConfiguration` + `HasColumnType(VarChar(120))` | `IEntityTypeConfiguration<T>` + **facetas fluentes** (`.HasMaxLength(120)`, `.HasPrecision(18, 2)`) |
| `[XSigla]`, `AsString()`, `AsSigla()` | `<Prefixo>SiglaAttribute` e `<Prefixo>LookupSuporte` **gerados** no Common (`LookupSuporte.tpl`) |
| `XOwnership` (posse por inquilino), cache `XIEntidadeEmCache` | **retirados** — não há multi-inquilino nem cache |

O mapa tipo → C# → faceta está em `ORM.Types.json` (`Mappings['csharp-efcore']`). Lá `Column` é um
**fragmento fluente** anexado a `pBuilder.Property(e => e.X)` — nunca um tipo de coluna cravado: o provedor
escolhe a coluna por convenção, e trocar de banco não exige regerar.

Mexer em template ⇒ regerar (`dase_cmd_generate_orm_code`) e **compilar** a solução; o gerador é determinístico
(arquivo sem mudança não é reescrito). Comentário de template é `{{# ... #}}`; cole-o ao bloco seguinte para não
deixar linha em branco no gerado.

## 7. Depois do MER: migração

Uma migração por mudança, no projeto Infra do módulo, com o Launcher como startup:

```powershell
dotnet ef migrations add <NomeDescritivo> --project Back/Modulo.Infra --startup-project Back/Launcher --context MODxDBContext --output-dir Migrations
```

- **Leia a migração gerada** antes de seguir: `"may result in the loss of data"` quase sempre é `DROP COLUMN` sem
  transporte; `CreateTable` de tabela com prefixo de outro módulo é espelho mal configurado.
- O Launcher aplica as migrações no boot (`Banco:MigrarNoBoot`).
- Migração já aplicada em outro ambiente **não se edita** — cria-se outra.

## 8. Armadilhas

| Armadilha | Certo |
|---|---|
| `add_field("<Tabela>ID")` achando que é PK | §3 — `PKType` + `validate` |
| Criar o campo da FK à mão | ligar com `add_reference` e deixar o campo nascer |
| Gerar sem `validate` depois da reference | FK sai `string`; rodar `validate` |
| Esquecer `document` | o MCP mexe no designer ativo, que pode ser outro MER |
| Editar arquivo gerado | some na próxima geração; use o `partial` sem `.Design` |
| `DesignName` não persiste / aviso "Design name is not defined" | benigno |
