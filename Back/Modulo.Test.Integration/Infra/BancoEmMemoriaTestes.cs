using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Modulo.Infra.Persistencia;

namespace Modulo.Test.Integration.Infra;

/// <summary>Garante que a corrida de integração usa o banco EM MEMÓRIA, e não o MySQL de desenvolvimento.</summary>
public sealed class BancoEmMemoriaTestes(FabricaAPI pFabrica)
{
    [Fact]
    public async Task Host_UsaSQLiteEmMemoriaComOSchemaDoModelo()
    {
        using var escopo = pFabrica.Services.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<MODxDBContext>();

        Assert.Equal("Microsoft.EntityFrameworkCore.Sqlite", contexto.Database.ProviderName);
        Assert.Contains(":memory:", contexto.Database.GetDbConnection().ConnectionString);
        Assert.Equal(2, await contexto.MODxSituacao.CountAsync(TestContext.Current.CancellationToken));
    }
}
