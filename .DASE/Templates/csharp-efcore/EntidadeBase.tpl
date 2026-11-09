{{ include "_Header.tpl" }}
#nullable enable

namespace {{ Model.Projects.Infra }}.Persistencia.Entidades;

{{# BASE de toda entidade de domínio do módulo (EF Core padrão — sem framework). No TootegaERP as
    quatro colunas de auditoria vinham da XEntidadeAuditavel da plataforma; aqui não há plataforma,
    e a base nasce GERADA no próprio módulo, para que nenhuma entidade dependa de classe escrita à
    mão. Quem preenche as colunas é o SaveChanges do DbContext (arquivo escrito à mão). #}}
/// <summary>
/// Base das entidades de domínio do módulo {{ Model.Module }}: as quatro colunas de auditoria,
/// preenchidas pelo <c>SaveChanges</c> do <c>{{ Model.Prefix }}DBContext</c>.
/// </summary>
public abstract class {{ Model.Prefix }}EntidadeAuditavel
{
    /// <summary>Instante (UTC) em que a linha foi criada.</summary>
    public DateTime DataCriacao { get; set; }

    /// <summary>Instante (UTC) da última alteração da linha.</summary>
    public DateTime DataAlteracao { get; set; }

    /// <summary>Usuário que criou a linha (<see cref="Guid.Empty"/> quando foi o sistema).</summary>
    public Guid UsuarioCriacaoID { get; set; }

    /// <summary>Usuário que alterou a linha por último (<see cref="Guid.Empty"/> quando foi o sistema).</summary>
    public Guid UsuarioAlteracaoID { get; set; }
}
