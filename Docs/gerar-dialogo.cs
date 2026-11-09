#:package HtmlAgilityPack@1.13.1
#:package Markdig@1.6.0
#:property TargetFramework=net10.0
#:property PublishAot=false
#:property Nullable=enable

// ─────────────────────────────────────────────────────────────────────────────────────────────────────────────
// Gera Docs/dialogo-programador-ia.html a partir de uma sessão exportada pelo Tootega Cockpit (.cockpit/TimeLine).
//
// Mantém só o DIÁLOGO: os pedidos do programador, as explicações do agente e as perguntas que o agente fez (com a
// resposta escolhida). Ficam de fora o raciocínio interno e os cartões de ferramenta (comandos, leituras, edições
// e suas saídas) — no lugar deles entra um resumo curto do que foi feito nos bastidores.
//
// Uso (da raiz do repositório):
//   dotnet run Docs/gerar-dialogo.cs                                   (usa a sessão padrão)
//   dotnet run Docs/gerar-dialogo.cs -- "<sessão.html>" "<saída.html>"
// ─────────────────────────────────────────────────────────────────────────────────────────────────────────────

using System.Net;
using System.Text;
using System.Text.RegularExpressions;

using HtmlAgilityPack;

using Markdig;

var pastaDocs = AppContext.GetData("EntryPointFileDirectoryPath") as string ?? Directory.GetCurrentDirectory();
var raiz = Path.GetFullPath(Path.Combine(pastaDocs, ".."));
var origem = args.Length > 0 ? args[0] : Path.Combine(raiz, ".cockpit", "TimeLine", "crie nesta pastas as estrutu.html");
var destino = args.Length > 1 ? args[1] : Path.Combine(pastaDocs, "dialogo-programador-ia.html");

if (!File.Exists(origem))
{
    Console.Error.WriteLine($"A sessão '{origem}' não existe. Exporte a conversa pelo Cockpit e informe o caminho como primeiro argumento.");
    return 1;
}

var documento = new HtmlDocument();
documento.Load(origem, Encoding.UTF8);
var linhaDoTempo = documento.DocumentNode.SelectSingleNode("//div[contains(concat(' ', normalize-space(@class), ' '), ' timeline ')]")
                   ?? throw new InvalidOperationException($"'{origem}' não tem a linha do tempo do Cockpit (div.timeline): não parece uma sessão exportada.");
var exportadoEm = Texto(documento.DocumentNode.SelectSingleNode("//div[@class='export-when']"));

var correcoes = Correcoes.Carregar(Path.Combine(pastaDocs, "dialogo-correcoes.json"));
var eventos = Cortar(Extrair(linhaDoTempo).ToList(), correcoes.UltimoPedido).Select(correcoes.Aplicar).ToList();
foreach (var semCorrecao in correcoes.PedidosSemCorrecao)
    Console.WriteLine($"AVISO: pedido sem correção registrada em dialogo-correcoes.json (sai como foi digitado): \"{Encurtar(semCorrecao.Replace('\n', ' '), 90)}\"");
var html = Montar(eventos, exportadoEm);
Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
File.WriteAllText(destino, html, new UTF8Encoding(false));

var pedidos = eventos.OfType<Pedido>().Count();
var respostas = eventos.OfType<Resposta>().Count();
var perguntas = eventos.OfType<Pergunta>().Sum(p => p.Questoes.Count);
var acoes = eventos.OfType<Acao>().Sum(a => a.Quantidade);
Console.WriteLine($"{pedidos} pedidos, {respostas} respostas, {perguntas} perguntas do agente, {acoes} ações resumidas → {destino}");
return 0;

// ── Extração ──────────────────────────────────────────────────────────────────────────────────────────────────

static IEnumerable<Evento> Extrair(HtmlNode pLinhaDoTempo)
{
    foreach (var no in pLinhaDoTempo.Descendants().Where(n => n.NodeType == HtmlNodeType.Element))
    {
        if (no.Name == "div" && TemClasses(no, "bubble", "user"))
            yield return new Pedido(Texto(no.SelectSingleNode(".//pre[contains(@class,'content')]")),
                                    Texto(no.SelectSingleNode(".//span[@class='bubble-time']")));
        else if (no.Name == "div" && TemClasses(no, "assistant-msg"))
        {
            // Preferência: o MARKDOWN ORIGINAL da fala (guardado no botão "copiar"), renderizado de novo pelo Markdig.
            // O HTML já renderizado pelo Cockpit erra o negrito colado a `código` (põe em negrito o trecho errado).
            var markdown = WebUtility.HtmlDecode(no.SelectSingleNode(".//button[@class='msg-copy']")?.GetAttributeValue("data-copy", "") ?? "");
            if (!string.IsNullOrWhiteSpace(markdown))
                yield return new Resposta(Renderizar(markdown));
            else if (no.SelectSingleNode(".//div[contains(concat(' ', @class, ' '), ' md ')]") is { } md)
                yield return new Resposta(Limpar(md));
        }
        else if (no.Name == "div" && TemClasses(no, "ask-card"))
            yield return new Pergunta(no.SelectNodes(".//div[@class='ask-card-q']")?.Select(Questao).ToList() ?? []);
        else if (no.Name == "details" && TemClasses(no, "tool-card"))
        {
            // O contador "×2" fica DENTRO do span do nome: o nome é só o texto próprio dele, sem os filhos.
            var noNome = no.SelectSingleNode(".//span[@class='tool-name']");
            var nome = WebUtility.HtmlDecode(string.Concat(noNome?.ChildNodes.Where(c => c.NodeType == HtmlNodeType.Text).Select(c => c.InnerText) ?? [])).Trim();
            var contagem = Texto(no.SelectSingleNode(".//span[@class='tool-count']")).TrimStart('×', 'x');
            if (nome != "Thinking")
                yield return new Acao(nome, int.TryParse(contagem, out var n) ? n : 1);
        }
        else if (no.Name == "div" && TemClasses(no, "turn-end"))
            yield return new FimDeTurno(Texto(no.SelectSingleNode(".//span[@class='turn-elapsed']")));
    }
}

/// <summary>
/// Mantém a conversa até o FIM DO TURNO do pedido <paramref name="pUltimoPedido"/> (inclusive) e descarta o resto.
/// Sem corte configurado (nulo), devolve tudo.
/// </summary>
static List<Evento> Cortar(List<Evento> pEventos, int? pUltimoPedido)
{
    if (pUltimoPedido is not { } ultimo)
        return pEventos;

    var pedidos = 0;
    for (var i = 0; i < pEventos.Count; i++)
    {
        if (pEventos[i] is Pedido && ++pedidos > ultimo)
            return pEventos[..i];
        if (pedidos == ultimo && pEventos[i] is FimDeTurno)
            return pEventos[..(i + 1)];
    }
    return pEventos;
}

static Questao Questao(HtmlNode pBloco)
{
    // Classe EXATA "ask-option": "contains" pegaria também o contêiner "ask-options", que repete a 1ª opção.
    var opcoes = pBloco.Descendants("div").Where(o => TemClasses(o, "ask-option")).Select(o => new Opcao(
        Texto(o.SelectSingleNode(".//span[@class='ask-opt-label']")),
        Texto(o.SelectSingleNode(".//span[@class='ask-opt-desc']")),
        TemClasses(o, "active"))).ToList();

    // A escolha é a opção ativa. Quando a resposta chega como TEXTO, o Cockpit marca "Other…" e põe o texto na
    // descrição — e se esse texto é o nome de uma das opções, é ela que foi escolhida.
    var ativa = opcoes.FirstOrDefault(o => o.Ativa);
    var resposta = ativa is null ? "(sem resposta registrada)"
        : ativa.Rotulo.StartsWith("Other", StringComparison.Ordinal) ? LimparResposta(ativa.Descricao) : ativa.Rotulo;

    return new Questao(Texto(pBloco.SelectSingleNode(".//span[@class='ask-card-chip']")),
                       Texto(pBloco.SelectSingleNode(".//div[@class='ask-question']")),
                       opcoes.Where(o => !o.Rotulo.StartsWith("Other", StringComparison.Ordinal))
                             .Select(o => o with { Ativa = o.Ativa || o.Rotulo == resposta })
                             .ToList(),
                       resposta);
}

static string LimparResposta(string pTexto)
{
    var texto = pTexto;
    var fim = texto.IndexOf("\". You can now continue", StringComparison.Ordinal);
    if (fim >= 0)
        texto = texto[..fim];
    return texto.Trim().Trim('"').Trim();
}

/// <summary>
/// Markdown → HTML pelo Markdig (CommonMark + tabelas e demais extensões). Os links do agente são relativos à RAIZ
/// do repositório (<c>CLAUDE.md</c>, <c>Back/...</c>); daqui, em Docs/, ganham "../".
/// </summary>
static string Renderizar(string pMarkdown)
{
    var pipeline = new Markdig.MarkdownPipelineBuilder().UseAdvancedExtensions().Build();
    var html = new HtmlDocument();
    html.LoadHtml(Markdig.Markdown.ToHtml(pMarkdown, pipeline));
    foreach (var link in html.DocumentNode.SelectNodes("//a[@href]")?.ToList() ?? [])
    {
        var href = link.GetAttributeValue("href", "");
        if (href.Length > 0 && !href.StartsWith('#') && !Regex.IsMatch(href, "^[a-z]+:", RegexOptions.IgnoreCase))
            link.SetAttributeValue("href", "../" + href.TrimStart('.', '/'));
    }
    return html.DocumentNode.OuterHtml;
}

/// <summary>O HTML da resposta, sem botões de copiar, sem numeração de linha e com links reapontados para o repositório.</summary>
static string Limpar(HtmlNode pMd)
{
    var copia = HtmlNode.CreateNode(pMd.OuterHtml);
    foreach (var lixo in copia.SelectNodes(".//button|.//*[contains(@class,'code-gutter')]")?.ToList() ?? [])
        lixo.Remove();
    foreach (var link in copia.SelectNodes(".//a[@href]")?.ToList() ?? [])
    {
        var href = link.GetAttributeValue("href", "");
        // O Cockpit grava links relativos a .cockpit/TimeLine (../../X); daqui, em Docs/, é ../X.
        if (href.StartsWith("../../", StringComparison.Ordinal))
            link.SetAttributeValue("href", "../" + href[6..]);
        else if (!href.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            link.Name = "span";
    }
    foreach (var no in copia.Descendants().ToList())
        no.Attributes.Remove("data-copy");
    return copia.InnerHtml;
}

static bool TemClasses(HtmlNode pNo, params string[] pClasses)
{
    var classes = pNo.GetAttributeValue("class", "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return pClasses.All(classes.Contains);
}

static string Texto(HtmlNode? pNo) => pNo is null ? "" : WebUtility.HtmlDecode(pNo.InnerText).Trim();

// ── Montagem ──────────────────────────────────────────────────────────────────────────────────────────────────

static string Montar(List<Evento> pEventos, string pExportadoEm)
{
    var corpo = new StringBuilder();
    var indice = new StringBuilder();
    var acoesPendentes = new Dictionary<string, int>();
    var numero = 0;

    void DespejarBastidores()
    {
        if (acoesPendentes.Count == 0)
            return;
        corpo.Append($"""<div class="bastidores" title="Comandos, leituras e edições que o agente executou neste trecho (omitidos)">⚙ Nos bastidores: {Resumo(acoesPendentes)}</div>""");
        acoesPendentes.Clear();
    }

    foreach (var evento in pEventos)
    {
        if (evento is Acao acao)
        {
            var categoria = Categoria(acao.Nome);
            if (categoria is not null)
                acoesPendentes[categoria] = acoesPendentes.GetValueOrDefault(categoria) + acao.Quantidade;
            continue;
        }

        DespejarBastidores();
        switch (evento)
        {
            case Pedido pedido:
                numero++;
                var primeiraLinha = pedido.Texto.Split('\n')[0];
                indice.Append($"""<li><a href="#pedido-{numero}">{Html(Encurtar(primeiraLinha, 110))}</a></li>""");
                corpo.Append($"""
                    <section class="fala programador" id="pedido-{numero}">
                      <header><span class="quem">👤 Programador</span><span class="num">Pedido {numero}</span><span class="hora">{Html(pedido.Hora)}</span></header>
                      <div class="texto-pedido">{Html(pedido.Texto)}</div>
                    </section>
                    """);
                break;

            case Resposta resposta:
                corpo.Append($"""<section class="fala agente"><header><span class="quem">🤖 Agente de IA</span></header><div class="md">{resposta.Html}</div></section>""");
                break;

            case Pergunta pergunta:
                // Como num chat: o agente pergunta (balão à esquerda) e o programador responde (balão à direita).
                corpo.Append("""<section class="fala pergunta"><header><span class="quem">🤖 Agente de IA · pergunta</span></header>""");
                foreach (var q in pergunta.Questoes)
                {
                    corpo.Append($"""<div class="questao"><span class="chip">{Html(q.Tema)}</span><p class="enunciado">{Html(q.Enunciado)}</p><ul class="opcoes">""");
                    foreach (var o in q.Opcoes)
                        corpo.Append($"""<li class="{(o.Ativa ? "escolhida" : "")}"><strong>{Html(o.Rotulo)}</strong><span>{Html(o.Descricao)}</span></li>""");
                    corpo.Append("</ul></div>");
                }
                corpo.Append("""</section><section class="fala programador resposta-pergunta"><header><span class="quem">👤 Programador · resposta</span></header>""");
                foreach (var q in pergunta.Questoes)
                    corpo.Append($"""<p><span class="chip">{Html(q.Tema)}</span> {Html(q.Resposta)}</p>""");
                corpo.Append("</section>");
                break;

            case FimDeTurno fim:
                corpo.Append($"""<div class="fim-turno">fim do turno{(fim.Duracao.Length > 0 ? $" · durou {Html(fim.Duracao)}" : "")}</div>""");
                break;
        }
    }
    DespejarBastidores();

    var totalPedidos = pEventos.OfType<Pedido>().Count();
    var totalRespostas = pEventos.OfType<Resposta>().Count();
    var totalAcoes = pEventos.OfType<Acao>().Where(a => Categoria(a.Nome) is not null).Sum(a => a.Quantidade);

    return Modelo
        .Replace("{{EXPORTADO}}", Html(DataDeExportacao(pExportadoEm)))
        .Replace("{{PEDIDOS}}", totalPedidos.ToString())
        .Replace("{{RESPOSTAS}}", totalRespostas.ToString())
        .Replace("{{ACOES}}", totalAcoes.ToString())
        .Replace("{{INDICE}}", indice.ToString())
        .Replace("{{CORPO}}", corpo.ToString());
}

/// <summary>Em que categoria uma ferramenta entra no resumo dos bastidores; nula = não aparece.</summary>
static string? Categoria(string pFerramenta) => pFerramenta switch
{
    "Write" => "arquivos criados",
    "Edit" or "MultiEdit" => "edições",
    "Read" => "leituras",
    "PowerShell" or "Bash" => "comandos",
    "Grep" or "Glob" => "buscas",
    "AskUserQuestion" or "ToolSearch" or "Skill" => null,
    _ when pFerramenta.StartsWith("mcp__dase__", StringComparison.Ordinal) => "operações no DASE",
    _ when pFerramenta.StartsWith("mcp__mssql", StringComparison.Ordinal) => "consultas ao banco",
    _ => "outras ações",
};

static string Resumo(Dictionary<string, int> pAcoes)
{
    var total = pAcoes.Values.Sum();
    var partes = pAcoes.OrderByDescending(p => p.Value).Select(p => $"{p.Value} {(p.Value == 1 ? Singular(p.Key) : p.Key)}");
    return $"{total} {(total == 1 ? "ação" : "ações")} ({string.Join(", ", partes)})";
}

static string Singular(string pPlural) => pPlural switch
{
    "arquivos criados" => "arquivo criado",
    "edições" => "edição",
    "leituras" => "leitura",
    "comandos" => "comando",
    "buscas" => "busca",
    "operações no DASE" => "operação no DASE",
    "consultas ao banco" => "consulta ao banco",
    _ => "outra ação",
};

/// <summary>"Exported on 11/9/2026, 1:54:29 PM" (formato americano do Cockpit) → "Sessão exportada em 09/11/2026 13:54".</summary>
static string DataDeExportacao(string pTexto)
{
    var data = pTexto.Replace("Exported on", "").Trim();
    return DateTime.TryParse(data, System.Globalization.CultureInfo.GetCultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out var quando)
        ? $"Sessão exportada em {quando:dd/MM/yyyy HH:mm}"
        : $"Sessão exportada em {data}";
}

static string Encurtar(string pTexto, int pMaximo) => pTexto.Length <= pMaximo ? pTexto : pTexto[..pMaximo].TrimEnd() + "…";

/// <summary>Escape mínimo para HTML. O arquivo é UTF-8: acento vai como letra, não como entidade (&amp;#245;).</summary>
static string Html(string pTexto) => pTexto.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");

// ── Correção ortográfica (versão publicada) ───────────────────────────────────────────────────────────────────

/// <summary>
/// Troca o texto digitado no chat pela versão revisada de dialogo-correcoes.json. A troca é do TEXTO INTEIRO do
/// pedido (não palavra a palavra): assim nada nas falas do agente é alterado por engano, e cada correção é uma
/// decisão explícita, revisável no arquivo.
/// </summary>
sealed class Correcoes
{
    private readonly Dictionary<string, string> _Pedidos;
    private readonly Dictionary<string, string> _Respostas;

    public List<string> PedidosSemCorrecao { get; } = [];

    /// <summary>A publicação termina no fim do turno deste pedido; nulo = publica tudo.</summary>
    public int? UltimoPedido { get; private init; }

    private Correcoes(Dictionary<string, string> pPedidos, Dictionary<string, string> pRespostas)
        => (_Pedidos, _Respostas) = (pPedidos, pRespostas);

    public static Correcoes Carregar(string pArquivo)
    {
        if (!File.Exists(pArquivo))
            return new Correcoes([], []);

        using var json = System.Text.Json.JsonDocument.Parse(File.ReadAllText(pArquivo, Encoding.UTF8));
        Dictionary<string, string> Ler(string pSecao) => json.RootElement.TryGetProperty(pSecao, out var lista)
            ? lista.EnumerateArray().ToDictionary(i => Normalizar(i.GetProperty("original").GetString()!), i => i.GetProperty("corrigido").GetString()!)
            : [];
        return new Correcoes(Ler("pedidos"), Ler("respostas"))
        {
            UltimoPedido = json.RootElement.TryGetProperty("ultimoPedido", out var ultimo) ? ultimo.GetInt32() : null,
        };
    }

    public Evento Aplicar(Evento pEvento)
    {
        switch (pEvento)
        {
            case Pedido pedido:
                if (_Pedidos.TryGetValue(Normalizar(pedido.Texto), out var corrigido))
                    return pedido with { Texto = corrigido };
                PedidosSemCorrecao.Add(pedido.Texto);
                return pedido;

            case Pergunta pergunta:
                return pergunta with
                {
                    Questoes = pergunta.Questoes
                        .Select(q => _Respostas.TryGetValue(Normalizar(q.Resposta), out var r) ? q with { Resposta = r } : q)
                        .ToList(),
                };

            default:
                return pEvento;
        }
    }

    /// <summary>Compara sem ligar para fim de linha (CRLF/LF) nem espaço nas pontas.</summary>
    private static string Normalizar(string pTexto) => pTexto.Replace("\r\n", "\n").Trim();
}

// ── Tipos ─────────────────────────────────────────────────────────────────────────────────────────────────────

abstract record Evento;
sealed record Pedido(string Texto, string Hora) : Evento;
sealed record Resposta(string Html) : Evento;
sealed record Pergunta(List<Questao> Questoes) : Evento;
sealed record Acao(string Nome, int Quantidade) : Evento;
sealed record FimDeTurno(string Duracao) : Evento;
sealed record Questao(string Tema, string Enunciado, List<Opcao> Opcoes, string Resposta);
sealed record Opcao(string Rotulo, string Descricao, bool Ativa);

static partial class Program
{
    const string Modelo = """
<!DOCTYPE html>
<html lang="pt-BR">
<head>
<meta charset="UTF-8" />
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
<meta name="color-scheme" content="light dark" />
<title>Diálogo entre o programador e o agente de IA — projeto Treinamento</title>
<style>
:root {
  --fundo: #f5f6f8; --superficie: #fff; --texto: #1d2330; --suave: #5b6475; --borda: #dde1e7;
  --prog: #1f5fbf; --prog-fundo: #e8f0fd; --agente: #2e7d32; --pergunta: #b26a00; --pergunta-fundo: #fff4e5;
  --codigo-fundo: #f3f4f7;
}
@media (prefers-color-scheme: dark) {
  :root { --fundo: #11151c; --superficie: #1a202a; --texto: #e6e9ef; --suave: #a3abba; --borda: #2c3442;
          --prog: #6ea3ff; --prog-fundo: #1b2a44; --agente: #6cc070; --pergunta: #f0a640; --pergunta-fundo: #33270f;
          --codigo-fundo: #11151c; }
}
* { box-sizing: border-box; }
body { margin: 0; background: var(--fundo); color: var(--texto); font: 15px/1.6 system-ui, "Segoe UI", Roboto, sans-serif; }
main { max-width: 960px; margin: 0 auto; padding: 24px 16px 64px; }
h1 { font-size: 1.7rem; margin: 0 0 4px; }
h2 { font-size: 1.2rem; margin: 28px 0 8px; }
a { color: var(--prog); }
.sub { color: var(--suave); margin: 0 0 16px; }
.intro, .indice { background: var(--superficie); border: 1px solid var(--borda); border-radius: 8px; padding: 16px 20px; }
.intro p, .intro li { margin: 6px 0; }
.legenda { display: flex; flex-wrap: wrap; gap: 12px; margin-top: 10px; font-size: .9rem; }
.legenda span { padding: 2px 10px; border-radius: 999px; border: 1px solid var(--borda); }
.numeros { display: flex; gap: 24px; flex-wrap: wrap; margin: 12px 0 0; font-size: .95rem; color: var(--suave); }
.numeros strong { color: var(--texto); font-size: 1.15rem; }
.indice ol { margin: 0; padding-left: 22px; }
.indice li { margin: 3px 0; }
/* ── O CHAT: programador à DIREITA, agente à ESQUERDA ───────────────────────────────────────────── */
.conversa { display: flex; flex-direction: column; gap: 6px; }
.fala { position: relative; max-width: 78%; background: var(--superficie); border: 1px solid var(--borda);
        border-radius: 16px; padding: 9px 15px 10px; box-shadow: 0 1px 2px rgb(0 0 0 / .06); }
.fala header { display: flex; gap: 10px; align-items: baseline; flex-wrap: wrap; font-size: .8rem; margin-bottom: 2px; }
.fala .quem { font-weight: 700; }
.fala .num { background: var(--prog); color: #fff; border-radius: 999px; padding: 0 9px; font-weight: 600; }
.fala .hora { color: var(--suave); }

/* Programador: balão azul à direita, "bico" no canto inferior direito. */
.programador { align-self: flex-end; background: var(--prog-fundo); border-color: color-mix(in srgb, var(--prog) 35%, transparent);
               border-bottom-right-radius: 4px; }
.programador header { justify-content: flex-end; }
.programador .quem { color: var(--prog); }
.programador[id] { margin-top: 30px; }          /* cada PEDIDO novo abre um bloco, com espaço antes */
.texto-pedido { white-space: pre-wrap; font-size: 1.02rem; }
.resposta-pergunta p { margin: 4px 0; }

/* Agente: balão neutro à esquerda, "bico" no canto inferior esquerdo. */
.agente, .pergunta { align-self: flex-start; border-bottom-left-radius: 4px; }
.agente .quem { color: var(--agente); }
.pergunta { background: var(--pergunta-fundo); border-color: color-mix(in srgb, var(--pergunta) 40%, transparent); }
.pergunta .quem { color: var(--pergunta); }

@media (max-width: 700px) { .fala { max-width: 94%; } }
.questao { margin: 8px 0 14px; }
.chip { display: inline-block; font-size: .78rem; border: 1px solid var(--pergunta); color: var(--pergunta); border-radius: 999px; padding: 0 8px; }
.enunciado { font-weight: 600; margin: 6px 0; }
.opcoes { margin: 0; padding-left: 20px; }
.opcoes li { margin: 4px 0; }
.opcoes li span { display: block; color: var(--suave); font-size: .9rem; }
.opcoes li.escolhida strong::after { content: "  ✔ escolhida"; color: var(--agente); font-size: .85rem; }
.bastidores { align-self: flex-start; color: var(--suave); font-size: .8rem; margin: 0 0 4px 14px; padding: 1px 10px;
              border-left: 2px dashed var(--borda); }
.fim-turno { align-self: center; color: var(--suave); font-size: .75rem; margin: 8px 0 0; padding: 2px 12px;
             border: 1px solid var(--borda); border-radius: 999px; background: var(--superficie); }
.fim-turno::before, .fim-turno::after { content: " — "; }
.md p { margin: 6px 0; }
.md ul, .md ol { margin: 6px 0; padding-left: 22px; }
.md table { border-collapse: collapse; margin: 8px 0; font-size: .9rem; display: block; overflow-x: auto; }
.md th, .md td { border: 1px solid var(--borda); padding: 4px 8px; vertical-align: top; }
.md th { background: var(--codigo-fundo); }
.md h1, .md h2, .md h3 { margin: 14px 0 6px; font-size: 1.05rem; }
.md blockquote { margin: 8px 0; padding: 4px 12px; border-left: 3px solid var(--borda); color: var(--suave); }
code.md-inline, .md code { background: var(--codigo-fundo); border-radius: 4px; padding: 0 4px; font: .88em Consolas, "Cascadia Code", monospace; }
.md pre { background: var(--codigo-fundo); border: 1px solid var(--borda); border-radius: 6px; padding: 10px 12px; overflow-x: auto;
           font: .85rem/1.5 Consolas, "Cascadia Code", monospace; }
.md pre code { background: none; padding: 0; font-size: inherit; }
pre.md-code { position: relative; background: var(--codigo-fundo); border: 1px solid var(--borda); border-radius: 6px; padding: 22px 12px 10px; overflow-x: auto; font: .85rem/1.5 Consolas, "Cascadia Code", monospace; }
pre.md-code code { background: none; padding: 0; }
.code-lang { position: absolute; top: 2px; right: 8px; font-size: .7rem; color: var(--suave); text-transform: uppercase; }
.code-row { display: block; }
.hljs-keyword, .hljs-built_in, .hljs-literal { color: #8250df; }
.hljs-string, .hljs-attr { color: #0a7d32; }
.hljs-comment, .hljs-doctag { color: #6e7781; font-style: italic; }
.hljs-number { color: #b35900; }
.hljs-title, .hljs-name, .hljs-tag { color: #0550ae; }
@media (prefers-color-scheme: dark) {
  .hljs-keyword, .hljs-built_in, .hljs-literal { color: #d2a8ff; }
  .hljs-string, .hljs-attr { color: #7ee787; }
  .hljs-number { color: #ffa657; }
  .hljs-title, .hljs-name, .hljs-tag { color: #79c0ff; }
}
footer { color: var(--suave); font-size: .85rem; margin-top: 40px; text-align: center; }
@media print { .fala { break-inside: avoid; } body { background: #fff; } }
</style>
</head>
<body>
<main>
<h1>Diálogo entre o programador e o agente de IA</h1>
<p class="sub">Como o projeto <strong>Treinamento</strong> foi construído, pedido a pedido · {{EXPORTADO}}</p>

<div class="intro">
  <p>Este documento mostra a <strong>conversa</strong> entre um programador e um agente de IA (Claude Code, operado pelo
  Tootega Cockpit) durante a construção deste projeto. Ficaram só as falas: o que o programador <strong>pediu</strong>,
  o que o agente <strong>explicou e decidiu</strong> e as <strong>perguntas</strong> que o agente fez quando a decisão era do programador.</p>
  <p>Foram retirados o raciocínio interno do agente e os detalhes técnicos de cada ação (comandos, saídas de terminal,
  conteúdo dos arquivos). No lugar deles aparece uma linha <em>"⚙ Nos bastidores"</em> resumindo o que foi feito naquele trecho.</p>
  <p><strong>O que observar ao ler:</strong></p>
  <ul>
    <li>como um pedido curto vira trabalho grande, e como o agente <strong>explora antes de agir</strong>;</li>
    <li>quando o agente <strong>pergunta</strong> e quando decide sozinho, deixando a decisão registrada;</li>
    <li>como o programador <strong>corrige o rumo</strong> no meio do caminho, com mensagens curtas;</li>
    <li>como o agente <strong>prova</strong> o que diz (compilou, testou, consultou) e <strong>admite os próprios erros</strong>.</li>
  </ul>
  <div class="legenda"><span>👤 Programador</span><span>🤖 Agente de IA</span><span>❓ Pergunta do agente</span><span>⚙ Bastidores (resumo)</span></div>
  <div class="numeros">
    <div><strong>{{PEDIDOS}}</strong> pedidos do programador</div>
    <div><strong>{{RESPOSTAS}}</strong> mensagens do agente</div>
    <div><strong>{{ACOES}}</strong> ações nos bastidores</div>
  </div>
</div>

<h2>Os pedidos</h2>
<nav class="indice"><ol>{{INDICE}}</ol></nav>

<h2>A conversa</h2>
<div class="conversa">
{{CORPO}}
</div>

<footer>Gerado por <code>Docs/gerar-dialogo.cs</code> a partir da sessão exportada pelo Tootega Cockpit.</footer>
</main>
</body>
</html>
""";
}
