using System.Reflection;

namespace Modulo.Infra.Persistencia.Rotinas;

/// <summary>
/// Lê o SQL das rotinas do banco (functions e procedures), guardado em arquivos <c>.sql</c> desta pasta e
/// EMBUTIDO na DLL (EmbeddedResource no Modulo.Infra.csproj). Quem usa são as migrações.
/// </summary>
/// <remarks>
/// <para>
/// Por que arquivo <c>.sql</c> e não texto dentro da migração: o SQL fica legível, com realce de sintaxe, e
/// pode ser testado à parte num cliente MySQL.
/// </para>
/// <para>
/// Por que o nome tem VERSÃO (<c>.v1</c>, <c>.v2</c>): uma migração é uma foto do passado e não pode mudar
/// depois de aplicada. Se ela lesse "o arquivo da function" sem versão, alterar a function mudaria também o
/// que as migrações ANTIGAS criam, e uma base nova sairia diferente da base que evoluiu passo a passo. Com a
/// versão no nome, cada migração aponta para um arquivo que nunca mais muda.
/// </para>
/// </remarks>
public static class RotinasSQL
{
    private static readonly Assembly _Assembly = typeof(RotinasSQL).Assembly;
    private const string Prefixo = "Modulo.Infra.Persistencia.Rotinas.";

    /// <summary>O SQL de <paramref name="pArquivo"/> (sem a extensão, ex.: <c>MODxFN_PrecoComDesconto.v1</c>).</summary>
    public static string Ler(string pArquivo)
    {
        var recurso = $"{Prefixo}{pArquivo}.sql";
        using var fluxo = _Assembly.GetManifestResourceStream(recurso)
            ?? throw new InvalidOperationException(
                $"O script de rotina '{pArquivo}.sql' não está embutido no Modulo.Infra (procurado: {recurso}). " +
                "Confira o nome do arquivo em Persistencia/Rotinas e o EmbeddedResource do Modulo.Infra.csproj. " +
                $"Embutidos hoje: {string.Join(", ", Arquivos())}.");
        using var leitor = new StreamReader(fluxo);
        return leitor.ReadToEnd();
    }

    /// <summary>Nomes (sem extensão) de todos os scripts embutidos.</summary>
    public static IReadOnlyList<string> Arquivos()
        => _Assembly.GetManifestResourceNames()
                    .Where(n => n.StartsWith(Prefixo, StringComparison.Ordinal) && n.EndsWith(".sql", StringComparison.Ordinal))
                    .Select(n => n[Prefixo.Length..^".sql".Length])
                    .Order()
                    .ToList();
}
