using Microsoft.EntityFrameworkCore;

using Modulo.Infra.Persistencia;
using Modulo.Test.Unit.Falsos;

namespace Modulo.Test.Unit.Infra;

/// <summary>
/// As migrações são do MySQL, e nenhum outro teste as aplica (unitário e integração usam SQLite em memória).
/// Este teste fecha o buraco: monta o modelo COM o provedor MySQL — sem conectar a servidor nenhum — e
/// confere que a última migração descreve exatamente esse modelo. Mexeu no MER, regerou o código e esqueceu
/// o `dotnet ef migrations add`? Falha aqui.
/// </summary>
public sealed class MigracoesTestes
{
    [Fact]
    public void ModeloMySQL_NaoTemMudancaSemMigracao()
    {
        var opcoes = new DbContextOptionsBuilder<MODxDBContext>()
            .UseMySQL("server=localhost;database=modelo_sem_conexao")
            .Options;
        using var contexto = new MODxDBContext(opcoes, new UsuarioAtualFixo(Guid.Empty));

        Assert.False(contexto.Database.HasPendingModelChanges(),
            "O modelo mudou e não há migração para isso. Rode: dotnet ef migrations add <Nome> " +
            "--project Back/Modulo.Infra --startup-project Back/Launcher --context MODxDBContext --output-dir Migrations");
    }

    [Fact]
    public void Migracoes_ExisteAoMenosAInicial()
    {
        var opcoes = new DbContextOptionsBuilder<MODxDBContext>()
            .UseMySQL("server=localhost;database=modelo_sem_conexao")
            .Options;
        using var contexto = new MODxDBContext(opcoes, new UsuarioAtualFixo(Guid.Empty));

        Assert.Contains(contexto.Database.GetMigrations(), m => m.EndsWith("_InicialModulo", StringComparison.Ordinal));
    }
}
