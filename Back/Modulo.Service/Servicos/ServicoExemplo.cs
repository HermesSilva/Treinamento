using Modulo.Common.Contratos;
using Modulo.Common.Excecoes;
using Modulo.Common.Lookups;
using Modulo.Common.Portas;

namespace Modulo.Service.Servicos;

/// <summary>Regra de negócio do exemplo. Valida TUDO e devolve todos os erros de uma vez.</summary>
public sealed class ServicoExemplo(IRepositorioExemplo pRepositorio)
{
    public Task<IReadOnlyList<ExemploDTO>> ListarAsync(CancellationToken pCancelamento)
        => pRepositorio.ListarAsync(pCancelamento);

    public async Task<ExemploDTO> ObterAsync(Guid pID, CancellationToken pCancelamento)
        => await pRepositorio.ObterAsync(pID, pCancelamento)
           ?? throw new NaoEncontradoExcecao($"O exemplo {pID} não foi encontrado: ele pode ter sido excluído por outro usuário.");

    public async Task<Guid> IncluirAsync(ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        await ValidarAsync(pDados, null, pCancelamento);
        return await pRepositorio.IncluirAsync(Normalizar(pDados), pCancelamento);
    }

    public async Task AlterarAsync(Guid pID, ExemploGravacaoDTO pDados, CancellationToken pCancelamento)
    {
        await ValidarAsync(pDados, pID, pCancelamento);
        if (!await pRepositorio.AlterarAsync(pID, Normalizar(pDados), pCancelamento))
            throw new NaoEncontradoExcecao($"O exemplo {pID} não foi encontrado: ele pode ter sido excluído por outro usuário.");
    }

    public async Task ExcluirAsync(Guid pID, CancellationToken pCancelamento)
    {
        if (!await pRepositorio.ExcluirAsync(pID, pCancelamento))
            throw new NaoEncontradoExcecao($"O exemplo {pID} não foi encontrado: ele pode já ter sido excluído por outro usuário.");
    }

    private static ExemploGravacaoDTO Normalizar(ExemploGravacaoDTO pDados) => pDados with { Nome = pDados.Nome.Trim() };

    private async Task ValidarAsync(ExemploGravacaoDTO pDados, Guid? pID, CancellationToken pCancelamento)
    {
        var erros = new Dictionary<string, List<string>>();
        void Erro(string pCampo, string pTexto)
        {
            if (!erros.TryGetValue(pCampo, out var lista))
                erros[pCampo] = lista = [];
            lista.Add(pTexto);
        }

        var nome = pDados.Nome?.Trim() ?? string.Empty;
        if (nome.Length == 0)
            Erro(nameof(pDados.Nome), "Informe o nome: é por ele que o exemplo é encontrado nas listas.");
        else if (nome.Length > 120)
            Erro(nameof(pDados.Nome), $"O nome tem {nome.Length} caracteres; o limite é 120.");
        else if (await pRepositorio.ExisteNomeAsync(nome, pID, pCancelamento))
            Erro(nameof(pDados.Nome), $"Já existe um exemplo chamado \"{nome}\". Use outro nome para não confundir os dois.");

        if (pDados.Preco < 0)
            Erro(nameof(pDados.Preco), "O preço não pode ser negativo.");

        if (!Enum.IsDefined(pDados.Situacao))
            Erro(nameof(pDados.Situacao), $"A situação {(short)pDados.Situacao} não existe. Escolha Ativo ou Inativo.");

        if (erros.Count > 0)
            throw new NegocioExcecao(
                "O exemplo não foi gravado: corrija os campos marcados.",
                erros.ToDictionary(e => e.Key, e => e.Value.ToArray()));
    }
}
