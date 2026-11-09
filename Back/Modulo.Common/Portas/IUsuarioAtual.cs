namespace Modulo.Common.Portas;

/// <summary>
/// Quem está fazendo o pedido. A implementação vive na API (lê o usuário autenticado); a Infra a usa
/// para carimbar a auditoria e o Service, para regra que dependa do autor.
/// </summary>
public interface IUsuarioAtual
{
    /// <summary>Identificador do usuário autenticado; <see cref="Guid.Empty"/> quando é o sistema ou anônimo.</summary>
    Guid UsuarioID { get; }
}
