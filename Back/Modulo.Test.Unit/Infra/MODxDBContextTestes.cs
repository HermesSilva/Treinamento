using Microsoft.EntityFrameworkCore;

using Modulo.Common.Lookups;
using Modulo.Infra.Persistencia.Entidades;

namespace Modulo.Test.Unit.Infra;

public sealed class MODxDBContextTestes : IDisposable
{
    private readonly BancoSQLiteMemoria _Banco = new();
    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    public void Dispose() => _Banco.Dispose();

    [Fact]
    public async Task Modelo_LookupSituacao_NasceSemeadaDoEnum()
    {
        await using var contexto = _Banco.NovoContexto();

        var linhas = await contexto.MODxSituacao.OrderBy(s => s.MODxSituacaoID).ToListAsync(Cancelamento);

        Assert.Equal(Enum.GetValues<MODxSituacao>(), linhas.Select(l => l.MODxSituacaoID));
        Assert.Equal(["Ativo", "Inativo"], linhas.Select(l => l.Valor));
    }

    [Fact]
    public async Task SaveChanges_Inclusao_CarimbaCriacaoEAlteracaoComOUsuarioAtual()
    {
        var antes = DateTime.UtcNow;
        var id = await IncluirAsync("Caneta");

        await using var leitura = _Banco.NovoContexto();
        var gravado = await leitura.MODxExemplo.SingleAsync(e => e.MODxExemploID == id, Cancelamento);
        Assert.Equal(_Banco.Usuario.UsuarioID, gravado.UsuarioCriacaoID);
        Assert.Equal(_Banco.Usuario.UsuarioID, gravado.UsuarioAlteracaoID);
        Assert.InRange(gravado.DataCriacao, antes, DateTime.UtcNow);
        Assert.Equal(gravado.DataCriacao, gravado.DataAlteracao);
    }

    [Fact]
    public async Task SaveChanges_Alteracao_AtualizaAlteracaoEPreservaCriacao()
    {
        var criador = _Banco.Usuario.UsuarioID;
        var id = await IncluirAsync("Caneta");
        var editor = Guid.NewGuid();
        _Banco.Usuario.UsuarioID = editor;

        await using (var contexto = _Banco.NovoContexto())
        {
            var entidade = await contexto.MODxExemplo.SingleAsync(e => e.MODxExemploID == id, Cancelamento);
            entidade.Preco = 99m;
            entidade.UsuarioCriacaoID = Guid.NewGuid(); // tentativa de adulterar a criação: tem de ser ignorada
            await contexto.SaveChangesAsync(Cancelamento);
        }

        await using var leitura = _Banco.NovoContexto();
        var gravado = await leitura.MODxExemplo.SingleAsync(e => e.MODxExemploID == id, Cancelamento);
        Assert.Equal(criador, gravado.UsuarioCriacaoID);
        Assert.Equal(editor, gravado.UsuarioAlteracaoID);
        Assert.True(gravado.DataAlteracao >= gravado.DataCriacao);
    }

    [Fact]
    public void Modelo_TodaChaveEstrangeira_ERestrictNuncaCascade()
    {
        using var contexto = _Banco.NovoContexto();

        var fks = contexto.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()).ToList();

        Assert.NotEmpty(fks);
        Assert.All(fks, fk => Assert.Equal(DeleteBehavior.Restrict, fk.DeleteBehavior));
    }

    private async Task<Guid> IncluirAsync(string pNome)
    {
        await using var contexto = _Banco.NovoContexto();
        var entidade = new MODxExemplo { MODxExemploID = Guid.NewGuid(), Nome = pNome, Preco = 1m, MODxSituacaoID = MODxSituacao.Ativo };
        contexto.MODxExemplo.Add(entidade);
        await contexto.SaveChangesAsync(Cancelamento);
        return entidade.MODxExemploID;
    }
}
