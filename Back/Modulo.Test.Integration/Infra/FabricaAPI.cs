using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

using Modulo.Infra.Persistencia;

[assembly: AssemblyFixture(typeof(Modulo.Test.Integration.Infra.FabricaAPI))]
// Uma conexão SQLite só, compartilhada pelo host inteiro, NÃO admite uso simultâneo: o xunit.runner.json
// deste projeto desliga o paralelismo entre classes.

namespace Modulo.Test.Integration.Infra;

/// <summary>
/// A aplicação INTEIRA (o Program do Launcher) em memória, com o MySQL trocado por SQLite EM MEMÓRIA.
/// Uma instância por assembly: os testes compartilham host e banco, como usuários reais compartilham o
/// sistema — por isso cada teste cria o próprio dado com nome único e não conta com banco vazio.
/// </summary>
/// <remarks>
/// O banco em memória vive enquanto a conexão estiver aberta: ela abre aqui, é a MESMA para todo
/// DbContext do host, e fecha no Dispose — nada sobra depois da corrida. O schema nasce por
/// <c>EnsureCreated</c> a partir do modelo, porque as migrações são do MySQL.
/// </remarks>
public sealed class FabricaAPI : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _Conexao = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder pBuilder)
    {
        pBuilder.UseEnvironment("Testing");
        // A conexão do MySQL nunca é aberta: o registro abaixo a substitui. O valor só existe para a
        // composição do módulo, que recusa conexão vazia.
        pBuilder.UseSetting("ConnectionStrings:DefaultConnection", "server=nao-usado-no-teste");
        pBuilder.UseSetting("Banco:MigrarNoBoot", "false");
        pBuilder.UseSetting("DocumentacaoAPI:Habilitada", "true");

        pBuilder.ConfigureTestServices(pServicos =>
        {
            // Tira o registro do DbContext com MySQL (opções + configuração) e põe o de SQLite.
            var doMySQL = pServicos.Where(d =>
                    d.ServiceType == typeof(DbContextOptions<MODxDBContext>) ||
                    d.ServiceType == typeof(IDbContextOptionsConfiguration<MODxDBContext>))
                .ToList();
            foreach (var registro in doMySQL)
                pServicos.Remove(registro);

            pServicos.AddDbContext<MODxDBContext>(o => o.UseSqlite(_Conexao));
        });
    }

    public async ValueTask InitializeAsync()
    {
        await _Conexao.OpenAsync();
        using var escopo = Services.CreateScope();
        await escopo.ServiceProvider.GetRequiredService<MODxDBContext>().Database.EnsureCreatedAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _Conexao.DisposeAsync();
    }
}
