using Microsoft.EntityFrameworkCore;

using Launcher.Configuracao;
using Modulo.API.Configuracao;
using Modulo.Infra.Persistencia;

var builder = WebApplication.CreateBuilder(args);

// ── Módulos ───────────────────────────────────────────────────────────────────
builder.Services.AddModuloAPI(builder.Configuration);

builder.Services.AddControllers(o =>
{
    o.Filters.Add<FiltroNegocioExcecao>();
    MensagensDeVinculacao.Aplicar(o);
});

var origens = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origens).AllowAnyHeader().AllowAnyMethod()));

// ── Documentação da API (OpenAPI nativo + Scalar; sem Swagger) ───────────────
var documentar = builder.Configuration.GetValue(DocumentacaoAPI.ChaveHabilitada, false);
if (documentar)
    builder.Services.AddDocumentacaoAPI();

var app = builder.Build();

// ── Migrações no boot ─────────────────────────────────────────────────────────
// Ordem fixa entre contextos: quando houver mais de um módulo, cada um entra aqui, na ordem das
// dependências (quem é espelhado migra antes de quem espelha).
if (app.Configuration.GetValue("Banco:MigrarNoBoot", true))
{
    using var escopo = app.Services.CreateScope();
    escopo.ServiceProvider.GetRequiredService<MODxDBContext>().Database.Migrate();
}

app.UseCors();
app.MapControllers();

if (documentar)
    app.MapDocumentacaoAPI();

app.Run();

/// <summary>Público para o <c>WebApplicationFactory&lt;Program&gt;</c> dos testes de integração.</summary>
public partial class Program;
