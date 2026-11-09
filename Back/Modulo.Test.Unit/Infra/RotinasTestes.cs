using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

using Modulo.Infra.Migrations;
using Modulo.Infra.Persistencia;
using Modulo.Infra.Persistencia.Rotinas;
using Modulo.Test.Unit.Falsos;

namespace Modulo.Test.Unit.Infra;

/// <summary>
/// As rotinas do banco (function e procedure) são do MySQL e não rodam em SQLite. O que se prova aqui, sem
/// banco nenhum, é a LIGAÇÃO: o SQL está embutido, a migração o aplica e o desfaz, e o EF sabe traduzir a
/// function no LINQ. A execução de verdade se confere contra o MySQL (veja o README, seção 7.13).
/// </summary>
public sealed class RotinasTestes
{
    [Theory]
    [InlineData("MODxFN_PrecoComDesconto.v1", "CREATE FUNCTION MODxFN_PrecoComDesconto")]
    [InlineData("MODxSP_ListarExemplosPorSituacao.v1", "CREATE PROCEDURE MODxSP_ListarExemplosPorSituacao")]
    public void Script_EstaEmbutidoECriaARotina(string pArquivo, string pEsperado)
        => Assert.Contains(pEsperado, RotinasSQL.Ler(pArquivo));

    [Fact]
    public void Script_Inexistente_ErroDizOQueProcurouEOQueExiste()
    {
        var erro = Assert.Throws<InvalidOperationException>(() => RotinasSQL.Ler("NaoExiste.v1"));

        Assert.Contains("NaoExiste.v1.sql", erro.Message);
        Assert.Contains("MODxFN_PrecoComDesconto.v1", erro.Message);
    }

    [Fact]
    public void Function_DeclaraQueNaoAlteraDados_ExigenciaDoBinaryLog()
    {
        var sql = RotinasSQL.Ler("MODxFN_PrecoComDesconto.v1");

        Assert.Contains("DETERMINISTIC", sql);
        Assert.Contains("NO SQL", sql);
    }

    [Fact]
    public void Migracao_UpCriaAsDuasRotinasEDownRemoveAsDuas()
    {
        var migracao = new CriarRotinasExemplo();

        var up = SqlDe(migracao.UpOperations);
        var down = SqlDe(migracao.DownOperations);

        Assert.Contains(up, s => s.Contains("CREATE FUNCTION MODxFN_PrecoComDesconto"));
        Assert.Contains(up, s => s.Contains("CREATE PROCEDURE MODxSP_ListarExemplosPorSituacao"));
        Assert.Contains("DROP FUNCTION IF EXISTS MODxFN_PrecoComDesconto;", down);
        Assert.Contains("DROP PROCEDURE IF EXISTS MODxSP_ListarExemplosPorSituacao;", down);
    }

    [Fact]
    public void Modelo_FunctionMapeadaParaOLINQ()
    {
        var opcoes = new DbContextOptionsBuilder<MODxDBContext>().UseMySQL("server=localhost;database=modelo_sem_conexao").Options;
        using var contexto = new MODxDBContext(opcoes, new UsuarioAtualFixo(Guid.Empty));

        var metodo = typeof(MODxDBContext).GetMethod(nameof(MODxDBContext.PrecoComDesconto))!;
        var funcao = contexto.Model.GetDbFunctions().SingleOrDefault(f => f.MethodInfo == metodo);

        Assert.NotNull(funcao);
        Assert.Equal("MODxFN_PrecoComDesconto", funcao.Name);
    }

    [Fact]
    public void PrecoComDesconto_ChamadoForaDoLINQ_ExplicaComoUsar()
    {
        var erro = Assert.Throws<NotSupportedException>(() => MODxDBContext.PrecoComDesconto(100m, 10m));

        Assert.Contains(nameof(MODxDBContext.CalcularPrecoComDescontoAsync), erro.Message);
    }

    private static List<string> SqlDe(IReadOnlyList<MigrationOperation> pOperacoes)
        => pOperacoes.OfType<SqlOperation>().Select(o => o.Sql).ToList();
}
