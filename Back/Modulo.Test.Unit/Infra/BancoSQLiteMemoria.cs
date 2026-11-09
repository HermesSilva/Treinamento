using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using Modulo.Infra.Persistencia;
using Modulo.Test.Unit.Falsos;

namespace Modulo.Test.Unit.Infra;

/// <summary>
/// Banco SQLite EM MEMÓRIA, um por teste: nasce com o schema do modelo (EnsureCreated), vive enquanto a
/// conexão estiver aberta e some no Dispose. Nada vai a disco.
/// </summary>
/// <remarks>
/// SQLite não cobra o que só o MySQL cobra (tamanho de coluna, precisão decimal). A migração do MySQL
/// é conferida pelo MigracoesTestes; o banco real, pelo E2E (Front/Tests).
/// </remarks>
internal sealed class BancoSQLiteMemoria : IDisposable
{
    private readonly SqliteConnection _Conexao = new("DataSource=:memory:");
    private readonly DbContextOptions<MODxDBContext> _Opcoes;

    public UsuarioAtualFixo Usuario { get; } = new(Guid.NewGuid());

    public BancoSQLiteMemoria()
    {
        _Conexao.Open();
        _Opcoes = new DbContextOptionsBuilder<MODxDBContext>().UseSqlite(_Conexao).Options;
        using var contexto = NovoContexto();
        contexto.Database.EnsureCreated();
    }

    /// <summary>Contexto NOVO a cada chamada — conferir em outro contexto prova que o dado chegou ao banco.</summary>
    public MODxDBContext NovoContexto() => new(_Opcoes, Usuario);

    public void Dispose() => _Conexao.Dispose();
}
