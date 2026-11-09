using Modulo.Common.Portas;

namespace Modulo.Test.Unit.Falsos;

/// <summary><see cref="IUsuarioAtual"/> com usuário trocável pelo teste.</summary>
internal sealed class UsuarioAtualFixo(Guid pUsuarioID) : IUsuarioAtual
{
    public Guid UsuarioID { get; set; } = pUsuarioID;
}
