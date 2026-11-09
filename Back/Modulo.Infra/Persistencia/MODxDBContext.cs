#nullable enable

using Microsoft.EntityFrameworkCore;

using Modulo.Common.Portas;
using Modulo.Infra.Persistencia.Entidades;

namespace Modulo.Infra.Persistencia;

// DbContext do módulo Modulo — EF Core padrão, sem framework.
//
// Parte ESCRITA À MÃO da classe parcial: o construtor, o OnModelCreating e o SaveChanges. Os DbSets e
// o ConfigurarModeloGerado vêm do MODxDBContext.Design.cs, gerado do MER (Back/MER-Modulo.dsorm) pelo
// DASE. Tabela, campo, FK, índice e seed NÃO se escrevem aqui: entram no MER e o código é regerado.
public sealed partial class MODxDBContext(DbContextOptions<MODxDBContext> pOptions, IUsuarioAtual pUsuario)
    : DbContext(pOptions)
{
    private readonly IUsuarioAtual _Usuario = pUsuario;

    protected override void OnModelCreating(ModelBuilder pBuilder)
    {
        // Parte gerada do MER: configurações de entidade, lookups e espelhos.
        ConfigurarModeloGerado(pBuilder);

        // Functions do banco que o LINQ sabe chamar (MODxDBContext.Rotinas.cs).
        ConfigurarRotinas(pBuilder);

        base.OnModelCreating(pBuilder);

        // DEPOIS do resto: exclusão por regra da aplicação, nunca cascata física.
        foreach (var fk in pBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }

    public override int SaveChanges(bool pAcceptAllChangesOnSuccess)
    {
        CarimbarAuditoria();
        return base.SaveChanges(pAcceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool pAcceptAllChangesOnSuccess, CancellationToken pCancellationToken = default)
    {
        CarimbarAuditoria();
        return base.SaveChangesAsync(pAcceptAllChangesOnSuccess, pCancellationToken);
    }

    /// <summary>
    /// Preenche as quatro colunas de auditoria de <see cref="MODxEntidadeAuditavel"/>. Na inclusão,
    /// criação e alteração recebem o mesmo instante; na alteração, a criação fica protegida.
    /// </summary>
    private void CarimbarAuditoria()
    {
        var agora = DateTime.UtcNow;
        var usuario = _Usuario.UsuarioID;

        foreach (var entrada in ChangeTracker.Entries<MODxEntidadeAuditavel>())
        {
            switch (entrada.State)
            {
                case EntityState.Added:
                    entrada.Entity.DataCriacao = agora;
                    entrada.Entity.UsuarioCriacaoID = usuario;
                    entrada.Entity.DataAlteracao = agora;
                    entrada.Entity.UsuarioAlteracaoID = usuario;
                    break;

                case EntityState.Modified:
                    entrada.Property(e => e.DataCriacao).IsModified = false;
                    entrada.Property(e => e.UsuarioCriacaoID).IsModified = false;
                    entrada.Entity.DataAlteracao = agora;
                    entrada.Entity.UsuarioAlteracaoID = usuario;
                    break;
            }
        }
    }
}
